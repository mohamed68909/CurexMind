# Executive Summary — CurexMind Comprehensive Audit

**Project:** CurexMind Healthcare & Hospital Management System  
**Audit Date:** 2026-11-17  
**Overall Quality Score:** **38.1 / 100**  
**Deployment Readiness Verdict:** **NO-GO (Critical Blockers Present)**

---

## 1. Executive Assessment

CurexMind demonstrates ambitious healthcare domain breadth on the backend (**32 ASP.NET Core 9 controllers, 289 HTTP endpoints, and 82 EF Core entities** spanning outpatient clinics, EMR/CDSS, pharmacy, laboratory, radiology, inpatient care, surgery, emergency triage, supply chain/CSSD, clinical trials, telemedicine, and billing) paired with a clean-looking **Next.js 15 + Tailwind CSS v4** visual shell.

However, rigorous runtime verification, live SQL Server probing, live browser testing, and line-by-line code inspection revealed **severe structural disconnects between automated test green-lights and actual runtime reality**:

1. **Five Core Frontend Pages Crash Immediately on Load (`FE-001`):** Logging in as an Administrator against the live backend and opening `/patients`, `/appointments`, `/stays`, `/invoices`, or opening a reviewed doctor profile (`/patient/doctors/[id]`) triggers immediate unhandled React `TypeError` crashes (`appointments.map is not a function`, `stays.map is not a function`, `Cannot read properties of undefined (reading 'substring')`) because frontend components assume DTO field names and pagination envelopes that do not match the backend API.
2. **100% In-Memory Backend Testing Masked SQL Server Crashes (`QA-001`, `DB-001`, `BE-001`, `BE-002`):** Although all 255 xUnit tests pass in 37.9s, every single test uses `EF Core UseInMemoryDatabase`. Against a real SQL Server instance:
   - `GET /api/doctor-workbench/order-sets` crashes with **HTTP 500 (`Invalid object name 'ClinicalOrderSets'`)** because `PendingModelChangesWarning` was suppressed in `DI.cs` instead of generating migrations.
   - Creating or updating appointments in `AppointmentService` crashes 100% on SQL Server (`InvalidOperationException`) because `BeginTransactionAsync(IsolationLevel.Serializable)` is invoked without `CreateExecutionStrategy().ExecuteAsync(...)` while `EnableRetryOnFailure` is active.
   - Registering a new patient crashes with SQL truncation (`Error 8152`) on migrated schemas where `Patients.NationalId` remains `nvarchar(14)` while `EncryptedStringConverter` outputs 48-character ciphertexts.
   - `GET /api/Staff` **timed out after `>15,008 ms`** due to an N+1 query storm across all `AspNetUsers` joined with `RefreshToken`.
3. **Critical Security & Clinical Safety Exposures (`SEC-001`–`SEC-010`, `BE-003`–`BE-005`):**
   - Plaintext MSDeploy production credentials (`PublishProfiles/*.pubxml`) exist unencrypted on disk (`SEC-001`).
   - SignalR `/hubs/live-queue` has **no authentication** and broadcasts live patient names, MRNs, and clinic specialties to `Clients.All` (`SEC-002`).
   - Missing `[HasPermission]` attributes allow any authenticated `Patient` to create global drug order sets and inject signed prescriptions into arbitrary clinical encounters (`SEC-003`), while **21 endpoints** lack patient ownership checks (IDOR/BOLA, `SEC-004`).
   - Eleven defined clinical safety error constants (including uncounted surgical sponges `SpongesNeedleCountsCorrect == false`, missing anesthesia pre-op clearance, pharmacy duplicate narcotics dispensing, and Schedule II self-witnessing) are **dead code** never enforced in services (`BE-003`, `BE-005`), and FEFO inventory consumption selects **already-expired batches first** (`BE-004`).
4. **70% Frontend–Backend Feature Gap (`FE-006`):** All 47 tasks in `TASKS.md` (`TASK-101` to `TASK-604`) remain `[ ]` unstarted; 22 of 32 backend controllers (including the entire Doctor Workbench, Pharmacy, Lab, Radiology, Inpatient Bed Map, ER, and Surgery modules) have zero UI pages.

---

## 2. Issue Distribution Matrix

| Category | Prefix | Critical | High | Medium | Low | Info | **Total** |
|---|---|:---:|:---:|:---:|:---:|:---:|:---:|
| Application Security | `SEC` | 10 | 6 | 2 | 0 | 0 | **18** |
| Backend Engineering | `BE` | 7 | 5 | 1 | 1 | 0 | **14** |
| Frontend Engineering | `FE` | 3 | 4 | 3 | 0 | 0 | **10** |
| Database Engineering | `DB` | 4 | 3 | 1 | 0 | 0 | **8** |
| QA & Automated Testing | `QA` | 1 | 3 | 1 | 1 | 0 | **6** |
| UI/UX Design | `UX` | 0 | 3 | 2 | 1 | 0 | **6** |
| Accessibility (WCAG) | `A11Y` | 0 | 2 | 2 | 1 | 0 | **5** |
| Performance Engineering | `PERF` | 1 | 2 | 2 | 1 | 0 | **6** |
| DevOps & Infrastructure | `DEVOPS` | 1 | 2 | 2 | 1 | 1 | **7** |
| **Grand Total** | — | **27** | **30** | **16** | **6** | **1** | **80** |

---

## 3. Project Quality Scorecard (0–100 Scale)

| Dimension | Score | Rating | Key Evidence & Limitations |
|---|:---:|---|---|
| **Architecture** | **52 / 100** | Needs Work | Clean layered backend (`Controllers -> Services -> EF`), `Result<T>` pattern; offset by 70% missing frontend modules, 19/19 client-only Next.js pages, 44KB God services, and split `[Authorize(Roles)]` vs `Permissions.cs` model. |
| **Backend** | **41 / 100** | Poor | Rich domain modeling (289 endpoints), builds with 0 errors (97 warnings); undermined by SQL Server transaction crashes, 11 dead clinical safety guards, 40+ unvalidated endpoints, and missing `UseStaticFiles()`. |
| **Frontend** | **28 / 100** | Critical | Production build compiles; however, 5 core screens crash on `200 OK` with `TypeError`, failed discharges/cancellations display fake "Success" alerts, 401 refresh races kill sessions, and 44 `any` casts hide contract drift. |
| **QA Coverage** | **38 / 100** | Poor | 255 xUnit & 13 Vitest tests pass, but 100% `UseInMemoryDatabase` masked fatal SQL bugs, Playwright fails 2/9 in Chromium, `tsc --noEmit` fails (`TS2339`), `npm run lint` fails (ESLint missing), and concurrency/encryption tests are false positives. |
| **Security** | **22 / 100** | Critical | Plaintext MSDeploy passwords on disk, unauthenticated SignalR PHI leak, prescription forgery, 21 Patient IDORs, `Manager->Admin` escalation, 50 seeded Doctors given `Admin`, hardcoded AES-CBC key, `X-Forwarded-For` bypass, Next.js RCE CVE, and raw card input. |
| **UI/UX** | **48 / 100** | Needs Work | Polished dashboard & landing aesthetics; degraded by 5 crashing list/detail views, 10/19 single-language pages (English forms inside Arabic RTL shell), 80+ physical `ml-/pl-/text-left` RTL violations, mobile header overflow (`x: -123px`), and dead buttons. |
| **Accessibility** | **34 / 100** | Poor | ~70+ inputs across 12 forms lack `<label htmlFor>`, 15+ icon-only buttons (including all 5 rating stars) lack `aria-label`, clickable `<div>` cards block keyboard users, `2.38:1` contrast failures, and `<44px` touch targets. |
| **Database** | **35 / 100** | Poor | Suppressed `PendingModelChangesWarning` hides missing `ClinicalOrderSets` table & `NationalId` `nvarchar(14)` truncation crash; random-IV encryption breaks SQL lookups; 0 `RowVersion` tokens; cascade delete on HIPAA audit logs; 35+ soft-delete unique index collisions. |
| **Performance** | **44 / 100** | Needs Work | Measured `>15,008 ms` timeout on `GET /api/Staff`; $O(N^2)$ EMPI table load; `5D+C+1` receptionist dashboard N+1; unindexed `RefreshToken.Token` `nvarchar(max)` joined on every user query; zero `.AsNoTracking()`. |
| **DevOps** | **39 / 100** | Poor | `docker-compose up` crashes out-of-the-box (missing `Jwt__Key`, unmigrated DB, broken `NEXT_PUBLIC_API_URL=http://api:5252`); missing `CurexMind.Web/.dockerignore`; root API container; no `/health` checks; CI skips E2E/lint/tsc/audit. |
| **OVERALL SCORE** | **38.1 / 100** | **Not Ready** | **Weighted engineering quality across all 10 audited disciplines.** |

---

## 4. Top 10 Immediate Remediation Priorities

1. **`SEC-001` / `SEC-013`:** Rotate exposed MSDeploy hosting credentials (`site71393`, `site80307`), delete plaintext credentials from `.pubxml` files, scrub git commit `71f9783` history, and remove hardcoded `DefaultUsers` password hashes.
2. **`FE-001` / `FE-004`:** Fix the 5 live frontend runtime `TypeError` crashes (`/patients`, `/appointments`, `/stays`, `/invoices`, `/patient/doctors/[id]`) and align frontend TypeScript interfaces with actual backend response contracts (`patientId`, `appointmentId`, `invoiceId`, `{ data }` / `{ stays }`, integer enums).
3. **`SEC-002` / `SEC-003` / `SEC-004` / `SEC-005` / `SEC-006`:** Lock down authorization — add `[Authorize]` to `QueueDisplayHub` and remove `Clients.All` PHI broadcast; add `[HasPermission]` to `DoctorWorkbenchController` order-set routes & `ScreenMedications`; split `Telemedicine.JoinRoom` from consultation start/complete; block `Manager -> Admin` promotion in `StaffService` & `DbSeeder`; enforce `User.HasAccessToPatient` / `User.GetDoctorId()` across all clinical/portal endpoints.
4. **`DB-001` / `DB-002` / `SEC-007`:** Remove `PendingModelChangesWarning` suppression, replace hardcoded-key random-IV `EncryptedStringConverter` inside `HasData` with DI-injected `AesGcm` + HMAC-SHA256 blind-index columns (`NationalIdHash`), widen `Patients` encrypted columns, and generate the missing EF Core migration (`ClinicalOrderSets`, `MedicalRecordAuditLogs`).
5. **`BE-001` / `BE-002`:** Wrap `AppointmentService` `Serializable` transactions in `_context.Database.CreateExecutionStrategy().ExecuteAsync(...)` and populate a valid `ServiceTypeId` in `ReceptionistWorkflowService.QuickRegisterWalkInPatientAsync` so core booking and walk-in workflows stop crashing on SQL Server.
6. **`BE-003` / `BE-004` / `BE-005` / `DB-003`:** Enforce all 11 dead-code clinical safety checks (block duplicate narcotics dispensing & self-witnessing, filter `ExpiryDate > DateTime.UtcNow` in FEFO stock deduction, enforce surgical pre-op clearance & sponge counts, enforce discharge clearances) and add `[Timestamp] RowVersion` concurrency tokens.
7. **`SEC-008` / `FE-002`:** Compute payment amounts strictly server-side from `Doctor.Price` / `Invoice`, eliminate free instant `Wallet` confirmation & raw credit-card collection in `Payment.Notes`, and remove deceptive `catch` blocks that show fake "Success" modals on failed discharges/cancellations.
8. **`SEC-010` / `SEC-011`:** Upgrade `next` (`15.5.24`) and vulnerable npm dependencies (`npm audit fix` for `GHSA-2464-fhr4-w9xw` RCE/cache-poisoning), and fix `AuthLimiter` in `Program.cs` so rate limiting cannot be bypassed via spoofed `X-Forwarded-For` headers.
9. **`PERF-001` / `PERF-002` / `PERF-003`:** Rewrite `StaffService.GetAllAsync` (`>15s` timeout) as a single SQL join query, move `RefreshToken` out of eager `OwnsMany` into an indexed `nvarchar(128)` table, and eliminate N+1 loops in EMPI & Receptionist services.
10. **`DEVOPS-001` / `QA-001` / `QA-002` / `QA-004`:** Fix `docker-compose.yml` (`Jwt__Key`, DB migration startup, browser-reachable `NEXT_PUBLIC_API_URL`), switch backend integration tests from `UseInMemoryDatabase` to SQLite/SQL Server Testcontainers, install ESLint, and fix broken Playwright E2E tests in CI.
