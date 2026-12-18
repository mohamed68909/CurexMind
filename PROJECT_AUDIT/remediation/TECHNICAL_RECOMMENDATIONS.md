# Technical Architecture & Engineering Recommendations

This document provides concrete architectural blueprints for resolving systemic root causes identified during the CurexMind audit.

---

## 1. Authenticated Field-Level PHI Encryption + Keyed Blind Indexes (`SEC-007`, `DB-001`, `DB-002`)

**Problem:** `new EncryptedStringConverter()` uses a hardcoded static key with unauthenticated random-IV AES-CBC, breaking SQL `==`, `LIKE`, unique indexes, and EF `HasData` snapshots.

**Recommended Blueprint:**
1. **Authenticated `AesGcm` Service:** Require a base64 32-byte `Encryption:MasterKey` and a separate 32-byte `Encryption:BlindIndexKey` validated at startup (`ValidateOnStart()`). Prefix ciphertexts with key version `v1:{base64(12B_nonce || 16B_tag || ciphertext)}`.
2. **DI-Aware EF Core Converter:** Inject `IEncryptionService` into `ApplicationDbContext` and apply `EncryptedStringConverter(_encryptionService)` inside `OnModelCreating` (never in static `HasData` seeders — move seed data to runtime `DbSeeder` in Development).
3. **Searchable & Unique Blind Indexes:** On `Patient`, store `NationalId` (encrypted `nvarchar(512)`) alongside `NationalIdHash` (`char(64)` = `Convert.ToHexString(HMACSHA256.HashData(blindKey, Normalize(nationalId)))`), with a filtered unique index:
   ```csharp
   builder.HasIndex(p => p.NationalIdHash)
          .IsUnique()
          .HasFilter("[IsDeleted] = 0 AND [NationalIdHash] IS NOT NULL");
   ```

---

## 2. Resource-Level Authorization & RBAC Unification (`SEC-004`, `SEC-012`, `SEC-016`, `BE-009`)

**Problem:** Controllers check coarse `[HasPermission]` (or legacy `[Authorize(Roles = "Admin")]`) without verifying whether the caller owns or treats the target `patientId` / `doctorId` / `encounterId`.

**Recommended Blueprint:**
1. Replace all remaining `[Authorize(Roles = ...)]` attributes in `InvoiceController`, `AppointmentsController`, `StaysController`, `PaymentsController`, and `DashboardController` with `[HasPermission(Permissions.*)]`.
2. Introduce `IClinicalAuthorizationService` using ASP.NET Core `IAuthorizationHandler` resource-based authorization (`_authorizationService.AuthorizeAsync(User, patientId, Operations.ReadPhi)`):
   - **`Patient` Role:** Allowed **only** if `Patients.Any(p => p.PatientId == targetPatientId && p.UserId == callerUserId)` OR an active, non-expired `PatientProxyAccess` record links `(targetPatientId, callerUserId)`.
   - **`Doctor` Role:** For mutations (`UpdateEncounter`, `SignOff`, `Prescribe`, `OperativeReport`), verify `Doctor.UserId == callerUserId` matches the encounter/session/booking physician.
   - **Segregation of Duties:** Enforce `approverUserId != createdByUserId` in `ApprovePurchaseOrderAsync`, `ReviewAspPreAuthAsync`, and `DispensePrescriptionAsync` (controlled-substance witness must verify credentials via a signed short-lived witness token or re-auth challenge).

---

## 3. Global Validation, Transaction Execution Strategy & Optimistic Concurrency (`BE-001`, `BE-007`, `DB-003`)

1. **Global FluentValidation Action Filter:** Register an `IAsyncActionFilter` in `AddControllers(options => options.Filters.Add<FluentValidationActionFilter>())` that automatically resolves `IEnumerable<IValidator<T>>` for every action argument and short-circuits with `400 ValidationProblemDetails` — eliminating manual per-controller boilerplate and closing all 41+ unvalidated endpoint gaps permanently.
2. **EF Core Retry-Safe Transactions:** Centralize multi-step writes behind a unit-of-work helper:
   ```csharp
   public async Task<Result<T>> ExecuteTransactionalAsync<T>(Func<Task<Result<T>>> operation, CancellationToken ct)
   {
       var strategy = _context.Database.CreateExecutionStrategy();
       return await strategy.ExecuteAsync(async () =>
       {
           await using var tx = await _context.Database.BeginTransactionAsync(ct);
           var result = await operation();
           if (result.IsSuccess) await tx.CommitAsync(ct);
           return result;
       });
   }
   ```
3. **Optimistic Concurrency & Immutable Audit Interception:**
   - Add `public byte[] RowVersion { get; set; } = [];` (`.IsRowVersion()`) to `Auditable`.
   - Override `SaveChangesAsync` in `ApplicationDbContext` to:
     - Convert `EntityState.Deleted` on `Auditable` entities into `EntityState.Modified` with `IsDeleted = true`, `DeletedOn = now`, and `DeletedById = _currentUserId`.
     - Throw `InvalidOperationException` if any `MedicalRecordAuditLog` entry enters `Modified` or `Deleted` state (`Append-Only` immutability).

---

## 4. OpenAPI-Driven Frontend Type Safety & Singleton Refresh Queue (`FE-001`, `FE-003`, `FE-004`, `FE-009`)

1. **Contract-First Type Generation:** Add `"generate:api": "npx openapi-typescript http://localhost:5252/swagger/v1/swagger.json -o src/api/schema.d.ts"` to `CurexMind.Web/package.json` and wrap `apiClient` with `openapi-fetch` or typed helpers. Any mismatch like `patient.id` vs `patient.patientId` or `{ data }` vs `{ items }` becomes an instant compile-time error in CI (`tsc --noEmit`).
2. **Singleton Refresh-Token Queue in `apiClient.ts`:**
   ```ts
   let refreshPromise: Promise<string> | null = null;

   // Inside 401 response interceptor:
   if (!refreshPromise) {
     refreshPromise = axios
       .post(`${baseURL}/api/Auth/refresh-token`, { refreshToken })
       .then((res) => {
         useAuthStore.getState().setTokens(res.data.token, res.data.refreshToken);
         return res.data.token as string;
       })
       .finally(() => { refreshPromise = null; });
   }
   const newToken = await refreshPromise;
   originalRequest.headers.Authorization = `Bearer ${newToken}`;
   return apiClient(originalRequest);
   ```
3. **Container-Safe Next.js API Proxy (`DEVOPS-001`):** Configure `rewrites()` in `next.config.ts` to proxy `/api/:path*` and `/hubs/:path*` to `process.env.INTERNAL_API_URL ?? 'http://localhost:5252'`. Client browser code calls relative `/api/...` URLs (eliminating CORS issues, `HttpOnly` cross-origin cookie issues, and build-time `NEXT_PUBLIC_API_URL=http://api:5252` failures in Docker!).
