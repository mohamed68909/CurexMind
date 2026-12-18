# CurexMind — Final Comprehensive Software Engineering Audit Report

**Audit Date:** 2026-11-17  
**Workspace:** `d:\Projects\hosptal Managment\ClincManagement`  
**Audit Team Disciplines:** Software Architecture, Backend (.NET 9), Frontend (Next.js 15), QA Automation, UI/UX Design, Application Security (OWASP/HIPAA), Database Engineering (EF Core 9/SQL Server), Performance Engineering, DevOps/Infrastructure, and Accessibility (WCAG 2.1 AA).

---

## 1. Audit Scope, Execution Methodology & Verification Coverage

Every accessible file and runtime surface in the repository was audited without modifying application code, database schemas, or production configurations:

1. **Static Code Inspection (100% Repository Coverage):**
   - **Backend (`CurexMind.API`):** `Program.cs`, `DI.cs`, all 32 Controllers, all 35 Services, all 47 Entity files (82 entities), all 40 EF Core Configurations, all 8 Migrations + Snapshot, all 25 Validator files, Authentication handlers, SignalR hubs, encryption helpers, and publish profiles.
   - **Backend Tests (`CurexMind.Tests`):** All 118 test classes + fixtures/helpers.
   - **Frontend (`CurexMind.Web`):** All 44 configuration, store, API client, component, page, unit test, and Playwright E2E files.
   - **Automation & Infrastructure:** `docker-compose.yml`, both `Dockerfile`s, `.github/workflows/ci.yml`, `showcase-automation/*`, and all engineering rule/report documents (`*_RULES.md`, `DEVELOPMENT_PLAN.md`, `TASKS.md`, `docs/*`).
2. **Dynamic Build, Static Analysis & Test Execution:**
   - `dotnet build CurexMind.sln -c Release` -> **Exit 0** (`18.4s`, **97 warnings**, 0 errors).
   - `dotnet test CurexMind.sln --no-build -c Release` -> **Exit 0** (`37.9s`, **255/255 passed** against EF InMemory).
   - `dotnet list CurexMind.sln package --vulnerable --include-transitive` -> **0 API vulnerabilities**, **1 High test transitive vulnerability** (`SQLitePCLRaw.lib.e_sqlite3@2.1.10`).
   - `npx tsc --noEmit` (`CurexMind.Web`) -> **Exit 1 (FAILED)** (`TS2339` at `e2e/management.spec.ts:26`).
   - `npm test` (`Vitest v4.1.11`) -> **Exit 0** (`8.4s`, **5/5 files, 13/13 passed**).
   - `npm run lint` (`next lint`) -> **Exit 1 (FAILED)** (`eslint` not installed or configured).
   - `npm run build` (`Next.js 15.5.24`) -> **Exit 0** (`36.0s`, 19 routes built).
   - `npm audit` (`CurexMind.Web`) -> **Exit 1 (FAILED)** (**12 vulnerabilities**: `1 Critical`, `10 High`, `1 Moderate`).
   - `npx playwright test --project=chromium` -> **Exit 1 (FAILED)** (**7 passed, 2 failed** out of 9 tests).
3. **Live Runtime Verification (SQL Server + API + Browser):**
   - Started `CurexMind.API` (`http://localhost:5252`) against local SQL Server (`ClinicDb`) and probed unauthenticated/authenticated endpoints, rate-limiting headers, static uploads, and schema drift.
   - Started `CurexMind.Web` (`http://127.0.0.1:5500`) and conducted a **102-step live Chromium browser inspection** across Desktop (`1440x900`) and Mobile (`375x812`), Arabic (`RTL`) and English (`LTR`), Light and Dark modes, and both `Admin` and `Patient` authenticated sessions, capturing **52 screenshot artifacts**.

---

## 2. Explicit Statement of Testing Limitations

In accordance with audit transparency rules, the following areas could not be executed dynamically and were evaluated via static analysis instead:
1. **Docker Image Builds & `docker-compose up` Execution:** The `docker` CLI/engine is not installed on this Windows host (`CommandNotFoundException`). Container defects (`DEVOPS-001`–`DEVOPS-003`) were verified deterministically through `Dockerfile`, `docker-compose.yml`, and `DI.cs` startup validation code.
2. **Destructive / Mutating Live Database Submissions:** Per Working Rules #3, #4, and #8, no live `POST`/`PUT`/`DELETE` mutations that alter persistent clinical records in the developer's `ClinicDb` were submitted in the browser; mutating defects (`BE-001`–`BE-007`, `FE-002`–`FE-004`) were verified through exact code paths, EF Core configurations, and read/auth probes.
3. **Firefox & WebKit Playwright Browsers & External Payment Gateways:** Playwright E2E was executed on Chromium (`7 passed, 2 failed`); Stripe/payment webhooks are unimplemented in code (`PaymentGatewaySettings` is unused dead code).

---

## 3. Cross-Phase Findings Synthesis

### Phase 2 — Backend Findings (`BE-001`–`BE-014`)
- **Fatal SQL Server Runtime Crashes:** `AppointmentService` calls `BeginTransactionAsync(IsolationLevel.Serializable)` without `CreateExecutionStrategy().ExecuteAsync(...)` while `EnableRetryOnFailure` is enabled (`BE-001`), crashing on every appointment write on SQL Server. `ReceptionistWorkflowService.QuickRegisterWalkInPatientAsync` leaves `Invoice.ServiceTypeId = Guid.Empty`, crashing on `FK_Invoices_ServiceTypes_ServiceTypeId` (`BE-002`).
- **Unimplemented Clinical Safety Invariants:** Eleven domain error constants are dead code (`BE-003`, `BE-005`). `PharmacyService` permits infinite re-dispensing of prescriptions, dispensing cancelled prescriptions, self-witnessing on Schedule II narcotics, and skips allergy checks. `InventoryAndCssdService` FEFO omits `ExpiryDate > UtcNow`, consuming expired stock first (`BE-004`). `SurgeryService` allows advancing into OR without anesthesia pre-op clearance and moving to PACU with `SpongesNeedleCountsCorrect == false`. `InpatientService` discharges patients with pending clearances and crashes the hospital-wide Ward Bed Map (`ToDictionary` HTTP 500) if two stays share a bed.
- **Data Loss & Broken Static Files:** `EmpiAndPortalService.MergePatientRecordsAsync` abandons 18+ clinical tables including `PatientAllergies`, and `UnmergePatientRecordsAsync` is a stub that restores zero records (`BE-006`). Missing `IValidator<UpdateDoctorScheduleRequest>` enables an infinite `while` loop DoS when `SlotDurationMinutes <= 0` (`BE-007`). Missing `app.UseStaticFiles()` causes every `/uploads/...` file to return `404 Not Found` (`BE-008`).

### Phase 3 — Frontend Findings (`FE-001`–`FE-010`)
- **Total Breakdown of Management List Screens:** Live browser testing confirmed all 4 Management list pages (`/patients`, `/appointments`, `/stays`, `/invoices`) and `/patient/doctors/[id]` (when reviews exist) crash immediately on `200 OK` with unhandled `TypeError` exceptions (`FE-001`).
- **Silent Error Swallowing & Fake Clinical Confirmation:** Failed bed discharges (`/stays`) and failed appointment cancellations (`/patient/appointments`) catch HTTP errors and present green `"Success!"` modals (`FE-002`), while failed doctor/appointment fetches invent fictional doctors (`"سارة محمد"`, `"Dr. Ahmed Hassan"`) and proceed to payment.
- **Session Self-Destruction Race:** `apiClient.ts` lacks a 401 refresh queue; concurrent requests send the same `refreshToken`, triggering `AuthService`'s replay-attack detector to revoke all user tokens (`FE-003`).
- **Architecture & Coverage:** 19/19 pages use `'use client'` (`FE-008`), `middleware.ts` is missing (`FE-007`), 44 `any` types violate `FRONTEND_RULES.md` (`FE-009`), and 22 of 32 backend controllers have zero UI (`FE-006`).

### Phase 4 & Accessibility — UI/UX & WCAG Findings (`UX-001`–`UX-006`, `A11Y-001`–`A11Y-005`)
- **Broken Bilingual & RTL Implementation:** All 5 Management Add/Edit forms render 100% hardcoded English LTR inside the Arabic RTL shell, while 5 Patient subpages render 100% hardcoded Arabic even in English mode (`UX-001`). Over 80 physical directional Tailwind classes (`text-left`, `pl-9`, `border-r`, `ml-auto`) misalign RTL tables, clip search inputs, and place sidebar borders on the wrong edge (`UX-002`).
- **Mobile Overflow & Dark Mode Flaws:** At `375x812`, the Landing header overflows horizontally (`x: -123.2px`, `UX-003`); `/patient` desktop dark mode renders low-contrast gray-on-gray headers (`UX-004`); zero skeleton loaders exist (`UX-005`).
- **Accessibility Deficits:** ~70+ form controls across all 12 forms lack `<label htmlFor>` + `id` bindings (`A11Y-001`), 15+ icon-only buttons (including all 5 doctor rating stars) have no accessible name (`A11Y-002`), doctor cards use non-keyboard `<div onClick>` (`A11Y-003`), and `text-slate-400` fails WCAG AA contrast at `2.38:1` (`A11Y-004`).

### Phase 5 — Security Findings (`SEC-001`–`SEC-018`)
- **Secrets & Credential Exposure:** Plaintext MSDeploy production passwords in `PublishProfiles/*.pubxml` (`SEC-001`) and hardcoded `Admin@mohamed.com` / `Patient@mohamed.com` password hashes in migrations/seeders (`SEC-013`).
- **Broken Access Control, Privilege Escalation & IDOR:** Unauthenticated `QueueDisplayHub` broadcasts PHI to `Clients.All` (`SEC-002`); missing `[HasPermission]` allows `Patient` users to create global drug order sets and prescribe on any encounter (`SEC-003`); 21 clinical/telemedicine/portal endpoints suffer from Patient-to-Patient IDOR (`SEC-004`); `Patient` holds `Telemedicine.JoinRoom` guarding consultation completion and fee billing (`SEC-005`); `Manager` can promote self to `Admin` and `DbSeeder` grants 50 mock Doctors `Admin` (`SEC-006`); `LabTechnician` can sign Radiology & Pathology reports (`SEC-012`).
- **Cryptography, Payments, File Uploads & CVEs:** `EncryptedStringConverter` always uses a hardcoded source key with unauthenticated AES-CBC (`SEC-007`); `PaymentService` trusts client-supplied `Amount` (`1 EGP`), auto-confirms `Wallet` for free, and stores raw credit card numbers in `Payment.Notes` (`SEC-008`); `ImageFileService` allows `"BM"` polyglot `.aspx`/`.html`/`.svg` uploads into `wwwroot` alongside unencrypted patient PDFs (`SEC-009`); `next@15.5.24` carries a Critical RCE/cache-poisoning advisory (`SEC-010`); `AuthLimiter` is bypassed via spoofed `X-Forwarded-For` (`SEC-011`, verified live).

### Phase 6, 7, 8 & 9 — QA, Database, Performance & DevOps Findings
- **Database (`DB-001`–`DB-008`):** Suppressed `PendingModelChangesWarning` hides missing `ClinicalOrderSets` table (`500` verified live) and `NationalId` `nvarchar(14)` ciphertext truncation (`DB-001`); random-IV encryption breaks SQL lookups/uniqueness (`DB-002`); 0 `RowVersion` tokens (`DB-003`); cascade delete on HIPAA audit logs/payments/invoices and role-assignment wipe in migration `20260902085606` (`DB-004`); 35+ soft-delete unique index collisions (`DB-005`); `Clinics.UpdatedById1` shadow FK (`DB-006`, verified in startup logs).
- **Performance (`PERF-001`–`PERF-006`):** `GET /api/Staff` timed out at `>15,008 ms` (`PERF-001`); $O(N^2)$ EMPI & `5D+C+1` receptionist N+1 storms (`PERF-002`); unindexed `RefreshToken.Token` `nvarchar(max)` (`PERF-003`); zero `.AsNoTracking()` (`PERF-004`); 30MB LOH upload buffering (`PERF-005`).
- **QA & DevOps (`QA-001`–`QA-006`, `DEVOPS-001`–`DEVOPS-007`):** 100% `UseInMemoryDatabase` test blindspot (`QA-001`), 2/9 failing Playwright E2E specs (`QA-002`), failing `tsc --noEmit` & missing ESLint (`QA-004`), broken out-of-the-box `docker-compose.yml` (`DEVOPS-001`), missing `CurexMind.Web/.dockerignore` (`DEVOPS-002`), root container without health checks (`DEVOPS-003`), and incomplete CI gates (`DEVOPS-004`).

---

## 4. Detailed Report Navigation

Refer to [ISSUES_REGISTER.md](./ISSUES_REGISTER.md) for the master 80-issue lookup table, `issues/*.md` for full 17-field technical issue specifications, and [remediation/PRIORITY_PLAN.md](./remediation/PRIORITY_PLAN.md) for the dependency-ordered execution plan.
