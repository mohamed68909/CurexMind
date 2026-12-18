# Phase 12 — Actionable Remediation Plan & Execution Sequencing

This roadmap sequences all **80 discovered issues** into four structured waves with explicit technical dependencies so fixes do not conflict or break downstream migrations/tests.

---

## Execution Dependency Graph

```mermaid
flowchart TD
    S0["Wave 0 (Day 1): Rotate Exposed Secrets, Upgrade CVEs & Patch Rate-Limiter / SignalR / OrderSet AuthZ"]
    S1["Wave 1 (Days 2-5): Fix Encryption + Blind Indexes -> Re-enable PendingModelChangesWarning -> Reconcile EF Migrations + RowVersion"]
    S2["Wave 2 (Days 5-8): Fix SQL Server Transactions, Clinical Safety Guards, RBAC Unification & Staff N+1"]
    S3["Wave 3 (Days 6-10): Generate OpenAPI TS Types -> Fix 5 Crashing Web Screens, 401 Queue, Silent Catches & Role Routing"]
    S4["Wave 4 (Week 3): Switch xUnit to SQL Server/Testcontainers, Fix ESLint/TSC/Playwright CI & Docker Compose"]
    S5["Wave 5 (Weeks 4+): Full Bilingual RTL/LTR, WCAG AA Labels/ARIA, & TASKS.md Clinical UI Milestones"]

    S0 --> S1
    S1 --> S2
    S2 --> S3
    S2 --> S4
    S3 --> S4
    S4 --> S5
```

> **Critical Dependency Rule:**
> 1. **`SEC-007` + `DB-002` + `DB-003` + `DB-006` MUST precede `DB-001`'s migration generation** — fixing `EncryptedStringConverter`, `NationalIdHash` blind indexes, `Auditable.UpdatedBy` `[NotMapped]`, and `RowVersion` columns together produces **one clean, unified EF Core migration** instead of multiple conflicting schema rewrites.
> 2. **`SEC-009` (moving private PDFs outside `wwwroot`) MUST precede `BE-008` (`app.UseStaticFiles()`)** — turning on `UseStaticFiles()` before relocating `wwwroot/uploads/patient-documents/` would expose confidential patient PDFs over unauthenticated HTTP!
> 3. **`BE-009` + `BE-013` (unifying backend RBAC & response DTOs) SHOULD precede `FE-001` + `FE-004` + `FE-005`** so frontend TypeScript types are generated once against finalized API envelopes and status codes.

---

## Phase 1 — IMMEDIATE: Critical Security, Clinical Safety & Data Integrity (`27 Critical` + Urgent Security)

| Step | Issues Resolved | Action Summary | Prerequisite |
|---:|---|---|---|
| **1.1** | `SEC-001`, `SEC-013`, `DEVOPS-002` | Rotate `site71393` & `site80307` MSDeploy passwords; strip `<Password>` from `.pubxml`; scrub commit `71f9783` via `git filter-repo`; remove hardcoded `DefaultUsers` hashes; harden `.dockerignore`. | None |
| **1.2** | `SEC-010`, `SEC-011` | Run `npm audit fix` / upgrade `next`, `postcss`, `sharp`, `undici`, `axios`, and `SQLitePCLRaw`; fix `AuthLimiter` in `Program.cs` to ignore untrusted `X-Forwarded-For`. | None |
| **1.3** | `SEC-002`, `SEC-003`, `SEC-005`, `SEC-006` | Add `[Authorize]` to `QueueDisplayHub` & delete `Clients.All.PatientCalled`; add `[HasPermission]` to `DoctorWorkbenchController` order-sets & `ScreenMedications`; split `Telemedicine.ManageConsultation` from `JoinRoom`; block `Manager -> Admin` in `StaffService` & fix `DbSeeder.cs:180` (`doctorRole.Id`). | None |
| **1.4** | `SEC-004`, `SEC-012`, `SEC-016` | Enforce `IPatientAuthorizationService` across all 21 patient/portal/telemedicine endpoints; verify `User.GetDoctorId()` on clinical mutations; fix `LabTechnician`, `Receptionist`, ASP, and PO role/SoD permissions. | Step 1.3 |
| **1.5** | `SEC-007`, `DB-001`, `DB-002`, `DB-003`, `DB-004` | Replace hardcoded AES-CBC with DI-injected `AesGcm` + `NationalIdHash`/`PassportNumberHash` blind indexes; remove `PendingModelChangesWarning` suppression; add `RowVersion`; change `Cascade` -> `Restrict` on audit/payment/invoice FKs; generate reconciled EF migration (`ClinicalOrderSets`, `MedicalRecordAuditLogs`, `Patients` lengths). | None |
| **1.6** | `BE-001`, `BE-002`, `BE-007`, `PERF-001` | Wrap `AppointmentService` transactions in `CreateExecutionStrategy().ExecuteAsync`; populate `ServiceTypeId` in `QuickRegisterWalkInPatientAsync`; guard `SlotDurationMinutes <= 0` + register global FluentValidation filter; rewrite `StaffService.GetAllAsync` as single SQL join (`<50ms`). | Step 1.5 |
| **1.7** | `BE-003`, `BE-004`, `BE-005`, `BE-006` | Enforce all 11 dead clinical safety guards (narcotics single-dispense + distinct witness + allergy block; `ExpiryDate > UtcNow` in FEFO; surgery pre-op & sponge counts; discharge clearances; Ward Map safe grouping); fix EMPI merge/unmerge across all 28+ patient tables. | Step 1.5 |
| **1.8** | `SEC-008`, `SEC-009`, `BE-008` | Compute payment amounts server-side, remove instant free `Wallet` bypass & raw credit-card text input; move `patient-documents` outside `wwwroot`, enforce image extension/re-encode whitelist, then enable scoped `app.UseStaticFiles()`. | None |
| **1.9** | `FE-001`, `FE-002`, `FE-003`, `DEVOPS-001` | Fix all 5 crashing pages (`/patients`, `/appointments`, `/stays`, `/invoices`, `/patient/doctors/[id]`), remove deceptive fake `"Success!"` catch blocks, add singleton `401` refresh queue in `apiClient.ts`, and fix `docker-compose.yml` (`Jwt__Key`, migration boot, Next.js `/api` rewrite). | Step 1.6 |
| **1.10** | `QA-001` | Switch `CustomWebApplicationFactory` from `UseInMemoryDatabase` to SQL Server LocalDB / Testcontainers executing `Database.MigrateAsync()`. | Step 1.5, 1.6 |

---

## Phase 2 — HIGH PRIORITY: Major Functional, Database, Accessibility & QA Stabilization (`30 High`)

1. **Backend & Database Integrity (`BE-009`–`BE-012`, `DB-005`–`DB-007`, `SEC-014`, `SEC-015`):**
   - Replace hardcoded `[Authorize(Roles = "Admin")]` on all 5 legacy controllers with `[HasPermission]` (`BE-009`).
   - Consolidate the 3 payment flows into one ledger service (`BE-010`), use `_userManager.SetEmailAsync` (`BE-011`), fix QuestPDF `.ThenInclude`s/cancelled watermarks/embedded Arabic fonts (`BE-012`), hash refresh tokens & fix expired-JWT logout (`SEC-014`), and HTML-encode all 7 printable clinical reports (`SEC-015`).
   - Add `WHERE [IsDeleted] = 0` to all 35+ unique indexes (`DB-005`), fix `Auditable.UpdatedBy` `[NotMapped]` & shadow FKs (`DB-006`), and make `MedicalRecordAuditLog` immutable `Append-Only` (`DB-007`).
2. **Frontend, Bilingual RTL, Mobile & Accessibility (`FE-004`, `FE-005`, `FE-007`, `UX-001`–`UX-003`, `A11Y-001`–`A11Y-002`):**
   - Fix `'ProfileImage'` upload field, `/patients/[id]` links/endpoints, enums, and `YYYY-MM-DD` date booking (`FE-004`).
   - Fix role post-login routing & relabel `/register` (`FE-005`), fix `ProtectedRoute` sync guard + `jwtDecode` (`FE-007`).
   - Localize all 10 single-language pages (`UX-001`), convert 80+ physical Tailwind classes to logical RTL utilities (`UX-002`), fix Landing `375px` mobile header & `"Wallet"` clipping (`UX-003`), and wire `<label htmlFor>` + `aria-label` across all forms and icon buttons (`A11Y-001`, `A11Y-002`).
3. **Performance, QA & Container Hardening (`PERF-002`, `PERF-003`, `QA-002`–`QA-004`, `DEVOPS-003`):**
   - Index `RefreshToken.TokenHash` & `PhoneNumber` (`PERF-003`), eliminate EMPI/Receptionist N+1 storms & `.Take(200)` pre-filter truncation (`PERF-002`).
   - Install ESLint, fix `tsc --noEmit` & Playwright E2E failures, rewrite false-positive encryption/concurrency tests (`QA-002`–`QA-004`), and add `USER $APP_UID` + `/health` endpoints (`DEVOPS-003`).
4. **Clinical Hospital UI Roadmap (`FE-006`):**
   - Execute `TASKS.md` Milestones 1–6 (Doctor Workbench, SignalR Queue TV, Pharmacy, Lab, Radiology, Bed Map, ER, Surgery, Inventory, Billing).

---

## Phase 3 — MEDIUM PRIORITY: Architecture, Reliability & UX Polish (`16 Medium`)

- `SEC-017`, `SEC-018`: Migrate refresh tokens to `HttpOnly` cookies + server logout call; add `CSP`/`HSTS`/`XFO`/`XCTO` headers & gate Swagger to Development.
- `BE-013`, `DB-008`: Fix `ResultExtention.ToProblem()` & clinical error status codes (`404`/`409`/`403`); fix `20260718171009` `Down()`, `CashDrawerShift` precision, and HVAC `ServiceTypes`.
- `FE-008`, `FE-009`, `FE-010`: Add `error.tsx`/`loading.tsx` boundaries, eliminate all 44 `any` usages, wire Invoice PDF & CSV buttons, and connect search/filters to server query params.
- `UX-004`, `UX-005`, `A11Y-003`, `A11Y-004`: Fix `/patient` dark mode & FOUC, replace spinners with skeleton loaders, cap dashboard unpaid invoices, fix keyboard cards/drawer focus traps, and meet `4.5:1` contrast + `44px` touch targets.
- `PERF-004`, `PERF-005`, `QA-005`, `DEVOPS-004`, `DEVOPS-005`: Add `.AsNoTracking()` & bounded pagination, stream file uploads/downloads without LOH arrays, expand unit/page tests, harden GitHub Actions CI, and untrack binary uploads + add Serilog/OpenTelemetry.

---

## Phase 4 — LOW PRIORITY & INFORMATIONAL: Hygiene & Documentation (`6 Low`, `1 Info`)

- `BE-014`: Resolve all 97 C# compiler warnings (`TreatWarningsAsErrors`), decompose 44KB God services, unify `IMedicationSafetyEngine`, and use `async Task Main`.
- `QA-006`, `DEVOPS-006`, `DEVOPS-007`: Isolate test uploads to temp directories, fix `showcase-automation` dependencies/UTF-8 base64, update `README.md` credentials/test counts, and document SQL backup/PITR runbooks.
- `UX-006`, `A11Y-005`, `PERF-006`: Polish brand lockup/RTL copyright/login icons, add `role="tablist"`/`role="alert"`, self-host `next/font/google`, and optimize `curexmind_logo.png`.
