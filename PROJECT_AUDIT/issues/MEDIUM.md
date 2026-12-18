# Medium Severity Issues (`16` Issues)

All 16 **MEDIUM** issues represent noticeable defects affecting security defense-in-depth, functionality, usability, reliability, accessibility, performance, or maintainability.

---

## `SEC-017` — JWT & RefreshToken Stored in `localStorage` Without Server-Side Logout Revocation
- **Issue ID:** `SEC-017`
- **Title:** JWT & 30-Day RefreshToken Stored in `localStorage` & Frontend Logout Never Calls Server Revocation
- **Category:** Security (Session Management)
- **Severity:** MEDIUM
- **Confidence Level:** Configuration Concern — Live Browser & Code Verified
- **Affected Component:** `authStore.ts`
- **Exact File Path:** `CurexMind.Web/src/store/authStore.ts`
- **Line Number:** Lines `65–114`
- **Description:** Both `token` and `refreshToken` are stored in browser `localStorage` (accessible to any XSS payload such as `SEC-015`), and `logout()` clears client storage without calling `POST /api/Auth/revoke-refresh-token`.
- **Technical Explanation:** Live browser network monitoring during Admin and Patient logouts confirmed **0 HTTP calls to `/api/Auth/revoke-refresh-token`**, leaving refresh tokens valid on the server for 30 days. Additionally, `authStore.ts:81-94` sets `isAuthenticated: true` inside `catch` even when `jwtDecode(token)` fails.
- **Steps to Reproduce:** Log in on `http://127.0.0.1:5500/login`, click Logout on `/dashboard`, and inspect DevTools Network tab (`0` revoke calls) and `authStore.ts:97-114`.
- **Expected Behavior:** Refresh tokens reside in `HttpOnly; Secure; SameSite=Strict` cookies, and logout awaits server-side token revocation before clearing local state.
- **Actual Behavior:** Client-only storage wipe leaves server sessions active for 30 days and exposes tokens to JavaScript reads.
- **Evidence:** `authStore.ts:65-68, 97-114`, live browser audit section 5.2.
- **Business Impact:** Shared hospital workstations or XSS exploits allow persistent 30-day session hijacking even after a clinician logs out.
- **Recommended Solution:** Move `refreshToken` into an `HttpOnly; Secure; SameSite=Strict` cookie, keep short-lived access tokens in memory, invoke `POST /api/Auth/revoke-refresh-token` inside `logout()`, and reject malformed tokens in `login()`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-018` — Missing HTTP Security Headers, Production Swagger Exposed, Shared CORS & Raw SQL Error Leaks
- **Issue ID:** `SEC-018`
- **Title:** Missing HTTP Security Headers (`CSP`, `HSTS`, `XFO`, `XCTO`), Unconditional Production Swagger, Broad CORS & Raw Exception Leaks
- **Category:** Security (OWASP A05 — Security Misconfiguration)
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Runtime Verified
- **Affected Component:** `Program.cs`, `next.config.ts`, `GlobalExceptionHandlerMiddleware.cs`, Core Services
- **Exact File Path:** `CurexMind.API/Program.cs`, `CurexMind.Web/next.config.ts`, `CurexMind.API/Services/{Patient,Doctor,Stay,Dashboard}Service.cs`, `Authentication/PermissionPolicyProvider.cs`
- **Line Number:** `Program.cs:26-38, 94-100`; `PatientService.cs:160`; `DoctorService.cs:154`; `StayService.cs:117`; `DashboardService.cs:91`; `PermissionPolicyProvider.cs:21`
- **Description:** Neither API nor Web sets `Strict-Transport-Security`, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, or `Content-Security-Policy`; Swagger UI runs in Production; CORS trusts shared `https://mohamed68909.github.io` + 7 localhost origins with `AllowCredentials()`; 4 services leak raw `ex.Message`; and `PermissionPolicyProvider` shadows standard named policies.
- **Technical Explanation:** Live probe `SecHeaders` returned empty values (`HSTS=;XCTO=;XFO=;CSP=`), violating `SECURITY_RULES.md` §2.1. `app.UseSwagger()` runs outside `if (app.Environment.IsDevelopment())`. Four services catch `Exception` and return `ex.InnerException?.Message` in Production responses, and `GlobalExceptionHandlerMiddleware` echoes unvalidated `X-Correlation-ID` headers.
- **Steps to Reproduce:** Inspect response headers from `GET http://localhost:5252/api/Doctors` (`evidence/test-outputs/live-api-probes.txt`) and `Program.cs:26-38, 94-100`.
- **Expected Behavior:** Strict security headers on both API & Next.js, Swagger gated to Development, environment-driven CORS origins, sanitized 500 messages, and `FallbackPolicyProvider` delegation.
- **Actual Behavior:** Zero security headers, public API schema exposure, cross-repo GitHub Pages credential trust, and internal SQL error disclosure.
- **Evidence:** `evidence/test-outputs/live-api-probes.txt` (`SecHeaders: HSTS=;XCTO=;XFO=;CSP=`), `Program.cs:94-95`.
- **Business Impact:** Clickjacking, MIME-sniffing, cross-project GitHub Pages origin attacks, and schema reconnaissance for attackers.
- **Recommended Solution:** Add security-header middleware + `UseHsts()`, gate Swagger to Development, load CORS origins per environment, sanitize `catch (Exception)` blocks, validate `X-Correlation-ID` (`^[a-zA-Z0-9-]{1,64}$`), and delegate unknown policy names to `FallbackPolicyProvider`.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-013` — `ResultExtention.ToProblem()` Reflection Bug, Universal `400` Error Status Codes & Mixed Paging Envelopes
- **Issue ID:** `BE-013`
- **Title:** `ResultExtention.ToProblem()` Reflection Hack, 100+ Domain Errors Defaulting to `400 Bad Request`, & Inconsistent Pagination Envelopes
- **Category:** Backend (API Consistency)
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Runtime & Code Verified
- **Affected Component:** `ResultExtention.cs`, `Error.cs`, `Errors/*.cs`, Paged Response DTOs
- **Exact File Path:** `CurexMind.API/Extentions/ResultExtention.cs`, `Abstractions/Error.cs`, `Errors/{Billing,ClinicalTrials,DoctorWorkflow,Emergency,Empi,Emr,Inpatient,Inventory,Laboratory,Pharmacy,Quality,Radiology,Receptionist,Surgery,Telemedicine}Errors.cs`
- **Line Number:** `ResultExtention.cs:8-23`, `Error.cs:9-16`
- **Description:** `ToProblem()` uses runtime reflection on Minimal API internals without setting `ObjectResult.StatusCode`, 100% of clinical `Error` constants omit the status-code constructor parameter (returning `400` instead of `404`/`409`/`403`), `Error.StatusCode` is mutable on static singletons, and pagination envelopes vary unpredictably (`{ data }`, `{ items }`, `{ stays }`, `[...]`).
- **Technical Explanation:** `Error(string Code, string Message, int StatusCode = 400)` defaults to `400`; all 16 clinical error files omit the 3rd argument even for `*NotFound`, `*AlreadyExists`, and `*Unauthorized` errors. `ToProblem()` also overwrites `ProblemDetails.Extensions` (wiping `traceId`/`correlationId`), while `AppointmentDetailsResponse.cs:34` leaks the EF `UploadedFile` entity and `AccountService.GetUserProfile` always projects `ProfileAvatar = null`.
- **Steps to Reproduce:** Request a non-existent clinical encounter ID `GET /api/clinical-encounters/00000000-0000-0000-0000-000000000001` (returns `400` instead of `404`), and compare response shapes in `live-api-authenticated-probes.txt`.
- **Expected Behavior:** Direct `ProblemDetails` construction preserving `StatusCode` and `traceId`, immutable `Error` records with accurate `404`/`409`/`403` codes, and a single `PagedResponse<T>` envelope across all controllers (this inconsistency directly caused `FE-001`!).
- **Actual Behavior:** Wrong HTTP status codes and 4 incompatible list response wrappers.
- **Evidence:** `ResultExtention.cs:12-22`, `Errors/PharmacyErrors.cs:7-30`, `evidence/test-outputs/live-api-authenticated-probes.txt`.
- **Business Impact:** Breaks HTTP client error handling, REST semantics, and caused frontend list crashes (`FE-001`).
- **Recommended Solution:** Rewrite `ToProblem()` without reflection (`new ObjectResult(problem) { StatusCode = error.StatusCode }`), make `Error` properties `init`-only, assign `404`/`409`/`403` status codes across `Errors/*.cs`, and standardize on `PagedResponse<T>`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-008` — 100% Client-Side SPA Anti-Pattern (`'use client'` on All 19 Pages) & Zero Error/Loading Boundaries
- **Issue ID:** `FE-008`
- **Title:** All 19 Next.js App Router Pages Declare `'use client'` & Omit `error.tsx` / `loading.tsx` / `not-found.tsx` Boundaries
- **Category:** Frontend (Next.js 15 Architecture)
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `CurexMind.Web/src/app/**`
- **Exact File Path:** All 19 `page.tsx` files and 3 route-group `layout.tsx` files under `CurexMind.Web/src/app/`
- **Line Number:** Line `1` (`'use client';`) of every page
- **Description:** Violating `FRONTEND_RULES.md` §2.1–2.2, 100% of pages and route-group layouts are Client Components with zero extracted leaf components (`src/components/` has only 2 files) and zero `error.tsx`, `loading.tsx`, or custom `not-found.tsx` files.
- **Technical Explanation:** Placing `'use client'` at the top of every route disables Server Components, prevents per-route SEO `metadata`, ships form/icon/alert JS in initial bundles, and without `error.tsx` boundaries, any data-mapping exception (`FE-001`) crashes the entire viewport instead of rendering a recoverable fallback card.
- **Steps to Reproduce:** Inspect line 1 of all 19 `src/app/**/page.tsx` files and verify absence of `error.tsx` files.
- **Expected Behavior:** Server Component shells export `metadata` and compose leaf `'use client'` widgets in `src/components/<domain>/`, protected by route-group `error.tsx` and `loading.tsx` boundaries.
- **Actual Behavior:** Pure client-side SPA behavior inside Next.js 15 with unrecovered full-screen crashes.
- **Evidence:** `src/app/page.tsx:1`, `src/app/unauthorized/page.tsx:1`, [FRONTEND_REPORT.md](../FRONTEND_REPORT.md) §3.3.
- **Business Impact:** Larger client bundles, slower initial interactivity, and zero fault isolation on component errors.
- **Recommended Solution:** Add `error.tsx`, `loading.tsx`, and `not-found.tsx` across `(management)` and `(patient)`, and refactor static shells (`page.tsx`, `unauthorized/page.tsx`) to Server Components with leaf interactive components.
- **Estimated Complexity:** High (3–5 days)

---

## `FE-009` — 44 Explicit TypeScript `any` Violations & Missing `ApiResponse<T>` Contract
- **Issue ID:** `FE-009`
- **Title:** 44 Explicit TypeScript `any` Usages Violate `Zero any Policy` & Mask Backend Contract Mismatches
- **Category:** Frontend (Type Safety)
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Stores, Pages & Tests in `CurexMind.Web/src/`
- **Exact File Path:** `CurexMind.Web/src/store/{authStore,settingsStore}.ts`, `src/app/**/*.tsx`
- **Line Number:** 44 exact lines documented in [FRONTEND_REPORT.md](../FRONTEND_REPORT.md) (e.g., `patients/[id]/page.tsx:34-36, 199, 254`, `authStore.ts:10, 13, 47, 125`)
- **Description:** `CurexMind.Web/src/` contains 44 explicit `any` annotations (`useState<any>`, `(res: any) =>`, `catch (err: any)`, `as any`), directly violating `FRONTEND_RULES.md` §4.1–4.2 and allowing `next build` to pass despite 5 fatal runtime crashes (`FE-001`).
- **Technical Explanation:** Untyped Axios `.then((res: any) => ...)` callbacks bypass TypeScript structural validation completely, while `ApiResponse<T>` mandated by `FRONTEND_RULES.md` §4.2 was never created.
- **Steps to Reproduce:** Search `:\s*any\b|as\s+any|<any` across `CurexMind.Web/src/` (44 matches).
- **Expected Behavior:** Zero `any` occurrences (`@typescript-eslint/no-explicit-any: error`), `unknown` with narrowing in `catch` blocks, and typed `apiClient.get<PatientListResponse>(...)` calls.
- **Actual Behavior:** Compiler blindspots hid broken property accesses (`patient.id`, `inv.id`, `rev.reviewerName`).
- **Evidence:** Complete 44-line list in subagent & [FRONTEND_REPORT.md](../FRONTEND_REPORT.md).
- **Business Impact:** Backend DTO changes silently cause production crashes instead of compile-time errors.
- **Recommended Solution:** Enable `@typescript-eslint/no-explicit-any`, replace `catch (err: any)` with `axios.isAxiosError(err)` type guards, and type every `apiClient` call and `useState` hook.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-010` — Dead UI Buttons (CSV, PDF, Bells), Fake `"Visit Type"` Filter (`gender`), & Client-Only 10-Row Search
- **Issue ID:** `FE-010`
- **Title:** Dead Interactive Buttons, Fake `"Visit Type"` Filter Wired to Unused `gender` State, & Broken Client-Only Search/Dropdowns
- **Category:** Frontend (Functional Completeness)
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Live Browser & Code Verified
- **Affected Component:** Patients List, Invoices List, Headers, Patient Directory, Add Appointment/Stay Forms
- **Exact File Path:** `CurexMind.Web/src/app/(management)/patients/page.tsx`, `invoices/page.tsx`, `appointments/add/page.tsx`, `stays/add/page.tsx`, `src/app/(patient)/patient/page.tsx`, `patient/rate/[id]/page.tsx`
- **Line Number:** `patients/page.tsx:48, 137-140`; `invoices/page.tsx:153-158`; `(management)/layout.tsx:265`; `(patient)/layout.tsx:111`; `patient/page.tsx:34, 83-115, 191-225`; `rate/[id]/page.tsx:66-70`
- **Description:** Multiple visible UI controls appear interactive (`cursor-pointer`, icons, pulsing badges) yet perform no action or operate on wrong/truncated state.
- **Technical Explanation:**
  1. `"تصدير CSV"` (`patients/page.tsx:137`), `"Download PDF"` (`invoices/page.tsx:153` — despite `GET /api/invoices/{id}/pdf` existing!), and both Header Notification Bells have zero `onClick` handlers.
  2. On `/patient`, `"Visit Type"` filter buttons (`All`, `In-Person`, `Online`) call `setGender('')` / `setGender('male')` / `setGender('female')` (`lines 191-225`), and `gender` is never read in `handleApplyFilters()`.
  3. `/patients` and `/patient` filter only the 10 rows currently loaded in memory instead of passing `?search=` to the server; `appointments/add` hardcodes 7 clinic UUIDs and fetches only `pageSize=10` patients/doctors; `stays/add` fetches `/api/Rooms` into unused `availableRooms`; `rate/[id]` drops `isPublic` from the POST body; and `genderHelper.ts` misclassifies `"Kareem"`/`"Salman"`/`"كريم"`/`"أنور"` via naive substring checks.
- **Steps to Reproduce:** Click Notification Bell on `/dashboard` or `/patient`, click `"In-Person"` filter on `/patient`, or search for patient #15 on `/patients`.
- **Expected Behavior:** Every rendered button executes its advertised action (or is hidden until implemented), filters pass server query params, and dropdowns use searchable async typeaheads.
- **Actual Behavior:** Dead clicks, non-functional filters, unselectable patients #11+, and ignored privacy toggles.
- **Evidence:** Live browser audit section 5 & `patient/page.tsx:191-225`.
- **Business Impact:** Erodes user trust, blocks CSV/PDF exports, and prevents scheduling appointments for patients beyond page 1.
- **Recommended Solution:** Wire Invoice PDF button to `GET /api/invoices/{id}/pdf`, implement CSV export, wire search/filter inputs to server query parameters with debounce, replace `pageSize=10` selects with async search comboboxes, and remove/implement dead notification bells.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DB-008` — Broken `Down()` Rollback Order, Manual Migration Edits, Missing `CashDrawerShift` Precision & HVAC `ServiceTypes`
- **Issue ID:** `DB-008`
- **Title:** Broken Migration `Down()` Rollback Order, Hand-Edited Migrations, Missing `CashDrawerShift` Precision, & Non-Medical HVAC Seed Data
- **Category:** Database
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Live Browser & Code Verified
- **Affected Component:** `Migrations/`, `QueueTokenConfiguration.cs`, `ServiceTypeConfiguration.cs`, `InvoiceConfiguration.cs`
- **Exact File Path:** `CurexMind.API/Migrations/20260718171009_AddDefaultPatientUser.cs`, `Migrations/20260902085606_AddPhase3To18HospitalEntities.cs`, `EntitiesConfigurations/{QueueToken,ServiceType,Invoice}Configuration.cs`
- **Line Number:** `20260718171009_*.cs:40-55`, `QueueToken.cs:44-50`, `ServiceTypeConfiguration.cs:20-41`, `InvoiceConfiguration.cs:102`
- **Description:** Migration `20260718171009` `Down()` fails on FK order; `20260902085606` has 190 lines of uncommitted manual edits (violating `BACKEND_RULES.md` §4.3); `20260528072149` is an empty no-op migration; `CashDrawerShift` lacks explicit `HasPrecision(18,2)` on 5 decimal columns; `InvoiceConfiguration` seeds bogus `CreatedDate`; and `ServiceTypeConfiguration` + `DbSeeder` seed HVAC services (`Installation`, `Maintenance`, `Emergency Repair`).
- **Technical Explanation:** `20260718171009` `Down()` deletes `AspNetUsers` (`5F24506C-...`) at line 40 before updating `Patients.UserId` away from that user at line 46, guaranteeing an FK violation on rollback. Live browser inspection on `/invoices/add` confirmed `Installation`, `Maintenance`, and `Emergency Repair` appear in the medical Service Type dropdown!
- **Steps to Reproduce:** Open `http://127.0.0.1:5500/invoices/add` and expand `"Service Type"`, or inspect `20260718171009_AddDefaultPatientUser.cs:40-55`.
- **Expected Behavior:** Clean immutable migrations with working `Down()` rollbacks, explicit `HasPrecision(18,2)` on all money columns, and medical `ServiceTypes` (`Consultation`, `Follow-Up`, `Procedure`, `Laboratory`, `Radiology`).
- **Actual Behavior:** Broken migration rollback, manual snapshot drift, implicit decimal precision warnings, and HVAC service options in a hospital billing form.
- **Evidence:** `20260718171009_*.cs:40-55`, `ServiceTypeConfiguration.cs:20-41`, live browser audit section 2 (`Invoices Add`).
- **Business Impact:** Failed emergency migration rollbacks and unprofessional non-medical billing categories visible to staff.
- **Recommended Solution:** Swap lines `40–44` and `46–51` in `20260718171009` `Down()`, add `.HasPrecision(18, 2)` to `CashDrawerShift`'s 5 decimal fields, fix `InvoiceConfiguration` `CreatedOn`, and migrate `ServiceTypes` to real clinical categories.
- **Estimated Complexity:** Low (< 2h)

---

## `QA-005` — 22/35 Backend Services, 25/25 Validators & 18/18 App Pages Have Zero Unit/Component Tests
- **Issue ID:** `QA-005`
- **Title:** Substantial Unit & Component Test Coverage Gaps Across Clinical Services, Validators, `apiClient`, & Frontend Pages
- **Category:** QA & Automated Testing
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Repository Verified
- **Affected Component:** `CurexMind.Tests/Unit/**`, `CurexMind.Web/src/__tests__/**`
- **Exact File Path:** `CurexMind.Tests/Unit/Services/`, `CurexMind.Web/src/__tests__/`
- **Line Number:** N/A
- **Description:** 22 of 35 backend services (all Phase 3–18 clinical services except `ClinicalOrderSet` and `EmrCdss` medication screening), all 25 FluentValidation validator files, `apiClient.ts`, and 18 of 19 Next.js pages have zero unit/component tests.
- **Technical Explanation:** Backend unit tests cover only 13 early services; Phases 3–18 rely solely on happy-path `InMemory` integration tests (1–2 tests per file, rarely testing negative security/clinical invariants — explaining why 11 clinical safety errors remained dead code and 21 IDOR routes went uncaught). On the frontend, only 13 unit tests exist across 5 files, and `ProtectedRoute.test.tsx:49, 69` fails to assert `queryByText('Should Not Render')` is null.
- **Steps to Reproduce:** Inspect `CurexMind.Tests/Unit/Services/` (15 files) vs `CurexMind.API/Services/` (35 files), and `CurexMind.Web/src/__tests__/` (5 files) vs `src/app/` (19 pages).
- **Expected Behavior:** Comprehensive unit tests covering positive, negative, boundary, validator, and authorization cases (`QA_RULES.md` §2.3 & §3.2: Loading, Success, Empty, Error states per screen).
- **Actual Behavior:** Sparse happy-path coverage leaving critical edge cases untested.
- **Evidence:** `evidence/test-outputs/frontend-vitest.txt` (5 files / 13 tests), file inventory of `CurexMind.Tests/Unit/`.
- **Business Impact:** High risk of regressions in complex clinical calculations, drug screening, billing splits, and UI states.
- **Recommended Solution:** Add unit test suites for all 25 validators, clinical safety state machines (Pharmacy, Surgery, Inpatient, EMPI, Billing), `apiClient` 401 refresh queuing, and all Management/Patient React pages across Loading/Success/Empty/Error states.
- **Estimated Complexity:** High (3–5 days)

---

## `UX-004` — Patient Portal Dark Mode Contrast/Toggle Defects, White `SweetAlert2` Flash & Pre-Hydration FOUC
- **Issue ID:** `UX-004`
- **Title:** Patient Portal Dark Mode Surface/Contrast Defects, Un-Themed White `SweetAlert2` Modals, & Reload Theme FOUC
- **Category:** UI/UX (Dark Mode & Design System)
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** `(patient)/layout.tsx`, `patient/page.tsx`, `patients/[id]/page.tsx`, `app/layout.tsx`, `globals.css`
- **Exact File Path:** `CurexMind.Web/src/app/(patient)/layout.tsx`, `src/app/layout.tsx`, `src/app/globals.css`, `src/app/(management)/patients/[id]/page.tsx`
- **Line Number:** `app/layout.tsx:19`, `globals.css:31-32`, `patients/[id]/page.tsx:208, 261`
- **Description:** Live dark-mode testing showed `/patient` desktop renders a washed-out medium-gray outer background with low-contrast gray-on-gray header links (`step_99_shot_1_patient_desktop_dark.png`), `/patient` mobile card state stayed white (`step_93_shot_2_patient_mobile_dark_card.png`), `SweetAlert2` modals always flash bright white, `patients/[id]` status badges lack `dark:` classes, and reloading in dark/LTR mode flashes white/RTL before hydration.
- **Technical Explanation:** `app/layout.tsx` omits an inline `<head>` script to apply `localStorage` theme/dir prior to React hydration; `SweetAlert2` calls never configure dark background/text classes; and `globals.css` uses custom `#070b13`/`#04060b` near-black hexes alongside arbitrary `indigo`/`teal` classes contrary to `UI_UX_RULES.md` §2 & §6.1.
- **Steps to Reproduce:** Toggle Dark Mode on `http://127.0.0.1:5500/patient` (`1440x900` and `375x812`) and reload the page.
- **Expected Behavior:** Consistent `#0f172a`/`#1e293b` dark surfaces with >= `7:1` text contrast (`UI_UX_RULES.md` §6.1), dark-themed modals, and zero FOUC on reload.
- **Actual Behavior:** Low-contrast patient header in dark mode, white modal flashes, and hydration flicker.
- **Evidence:** `evidence/screenshots/step_99_shot_1_patient_desktop_dark.png`, `step_93_shot_2_patient_mobile_dark_card.png`.
- **Business Impact:** Eye strain during night-shift hospital use and degraded visual consistency in the Patient Portal.
- **Recommended Solution:** Fix `dark:bg-slate-950` / `dark:text-slate-100` classes on `(patient)/layout.tsx` and `patient/page.tsx`, wrap `Swal.fire` in a theme-aware helper, and add a tiny synchronous theme/dir init script in `src/app/layout.tsx`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `UX-005` — Zero Mandated Skeleton Loaders (Spinners Everywhere) & Unpaginated 141-Invoice Dump on Dashboard
- **Issue ID:** `UX-005`
- **Title:** Full-Container Spinners Used Instead of Mandated Skeleton Loaders & Dashboard Renders All 141 Unpaid Invoices Unpaginated
- **Category:** UI/UX
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** All 14 Data-Fetching Pages & `/dashboard` (`DashboardService.cs`)
- **Exact File Path:** `CurexMind.Web/src/app/(management)/dashboard/page.tsx`, `CurexMind.API/Services/DashboardService.cs`
- **Line Number:** `DashboardService.cs:71-82`, `dashboard/page.tsx:310-390`
- **Description:** Directly violating `UI_UX_RULES.md` §4.3 (*"حظر الشاشات البيضاء الدوارة — البديل هو الهياكل العظمية التفاعلية Skeleton Loaders"*), zero skeleton loaders exist anywhere in `CurexMind.Web`, and `/dashboard` dumps all 141 unpaid invoices onto the overview screen without pagination or a `.Take(5)` cap.
- **Technical Explanation:** Every page renders a centered `Loader2` / spinning border circle while fetching (`step_31.png`, `step_42.png`, `step_48.png`), causing severe layout shift on data arrival, while `DashboardService.cs:71-82` queries all unpaid invoices with no `.Take(...)` limit.
- **Steps to Reproduce:** Visit `/dashboard`, `/patients`, `/stays`, or `/invoices` and observe loading spinners and the 141-row invoice follow-up list on `/dashboard`.
- **Expected Behavior:** Reusable table/card `<Skeleton />` placeholders matching page geometry, and top-5/10 summary lists on `/dashboard` with `"عرض الكل"` linking to `/invoices?status=Unpaid`.
- **Actual Behavior:** Jarring full-box spinners and an excessively long 141-item dashboard page.
- **Evidence:** `evidence/screenshots/step_31.png`, `step_42.png`, `step_48.png`, live browser audit section 2.
- **Business Impact:** Increases perceived latency, causes layout shift, and overwhelms receptionists scanning the executive dashboard.
- **Recommended Solution:** Build `<TableSkeleton />` and `<CardGridSkeleton />` components for all data views and cap `DashboardService` `InvoicesToFollowUp` to `.OrderByDescending(i => i.CreatedOn).Take(8)`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `A11Y-003` — Non-Keyboard `<div onClick>` Doctor Cards, Suppressed Focus Rings & Missing Drawer Focus Trap
- **Issue ID:** `A11Y-003`
- **Title:** Keyboard-Inaccessible `<div onClick>` Interactive Elements, Stripped Focus Outlines, & Untrapped Mobile Drawer (WCAG 2.1.1, 2.4.3, 2.4.7)
- **Category:** Accessibility
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `patient/page.tsx`, `patients/add/page.tsx`, `patient/rate/[id]/page.tsx`, `(management)/layout.tsx`
- **Exact File Path:** `CurexMind.Web/src/app/(patient)/patient/page.tsx`, `src/app/(management)/patients/add/page.tsx`, `src/app/(management)/layout.tsx`
- **Line Number:** `patient/page.tsx:150, 299-303`, `patients/add/page.tsx:177-189`, `rate/[id]/page.tsx:160, 201`, `(management)/layout.tsx:136-222`
- **Description:** Doctor cards and avatar dropzones use non-focusable `<div onClick>` handlers, search/star controls strip focus rings via `outline-none`, and the mobile navigation drawer lacks `role="dialog"`, `Escape` handling, and focus trapping.
- **Technical Explanation:** Keyboard-only `Tab` users skip `<div onClick>` cards completely, cannot see focus position on `outline-none` controls, and tab behind the open mobile drawer backdrop into obscured page links.
- **Steps to Reproduce:** Navigate `http://127.0.0.1:5500/patient` or the mobile `/dashboard` drawer using only `Tab`, `Enter`, and `Escape`.
- **Expected Behavior:** Semantic `<Link>` / `<button>` elements with visible `focus-visible:ring-2 focus-visible:ring-sky-500` outlines and accessible modal drawer focus management.
- **Actual Behavior:** Keyboard users cannot open doctor profiles from card bodies, upload avatars, see star focus, or close mobile drawers with `Escape`.
- **Evidence:** `patient/page.tsx:150, 299-303`, `(management)/layout.tsx:136-222`.
- **Business Impact:** Blocks motor-impaired and keyboard-reliant clinicians and patients.
- **Recommended Solution:** Convert clickable `<div>`s to semantic `<Link>`/`<button>`/`<label>`, replace bare `outline-none` with `focus-visible:ring-2`, and add `role="dialog" aria-modal="true"` + focus trap/`Escape` listener to mobile drawers.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `A11Y-004` — Low Text Contrast (`2.38:1` on `text-slate-400`) & Sub-44px Interactive Touch Targets (`25px–39px`)
- **Issue ID:** `A11Y-004`
- **Title:** Insufficient WCAG Color Contrast (`2.38:1–2.75:1`) & Sub-44px Medical Tablet Touch Targets
- **Category:** Accessibility / UI/UX
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Live Browser Measured
- **Affected Component:** Typography, Footers, Header Toggles & Table Action Buttons
- **Exact File Path:** `CurexMind.Web/src/app/page.tsx`, `(management)/layout.tsx`, `(patient)/layout.tsx`, `patients/page.tsx`, `appointments/page.tsx`, `invoices/page.tsx`
- **Line Number:** `patients/page.tsx:282, 289`, `appointments/page.tsx:208`, `invoices/page.tsx:154`, `(patient)/layout.tsx:223`
- **Description:** Secondary clinical labels/timestamps using `text-slate-400` on light surfaces (`2.38:1–2.54:1`) and `text-slate-600` on dark footers (`2.75:1`) fail WCAG 1.4.3 AA (`4.5:1`), while header/mobile/table buttons measure `25.6px–39.6px` (violating `UI_UX_RULES.md` §4.2 >= `44px` `h-11`).
- **Technical Explanation:** Live browser geometry measurements recorded `"EN"` toggle at `37.5×25.6px`, mobile Dark Mode at `31.6×31.6px`, Hamburger at `33.6×33.6px`, and table icon buttons (`p-1.5`) at `28×28px`, combined with `9px–10px` font sizes.
- **Steps to Reproduce:** Measure button bounding boxes at `375x812` on `/`, `/dashboard`, and `/patient`, and check contrast of `text-slate-400` on `bg-slate-50`.
- **Expected Behavior:** Minimum `4.5:1` contrast (`text-slate-600` on light, `text-slate-300` on dark), >= `12px` (`text-xs`) clinical text, and >= `44×44px` (`min-h-11 min-w-11`) touch targets.
- **Actual Behavior:** Low-contrast muted text and cramped touch targets prone to mis-taps on ward tablets.
- **Evidence:** Live browser audit sections 7 & 8; `evidence/screenshots/step_78.png`, `step_99_shot_1_patient_desktop_dark.png`.
- **Business Impact:** Misread clinical timestamps/subtitles and accidental mis-taps on iPads/mobile devices.
- **Recommended Solution:** Upgrade muted text tokens from `slate-400` to `slate-600 dark:slate-300`, enforce `min-h-11 min-w-11` on all header/drawer/table action buttons, and eliminate sub-12px font sizes.
- **Estimated Complexity:** Low (< 2h)

---

## `PERF-004` — Zero `.AsNoTracking()` Across 30+ Services, Unbounded Pagination (`page < 1` SQL Crash) & Zero Caching
- **Issue ID:** `PERF-004`
- **Title:** Missing `.AsNoTracking()` Across Read Queries, Unbounded Pagination (`OFFSET` Crash / `pageSize = 1000000`), & Zero Caching
- **Category:** Performance / Backend
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** All 21 Clinical Services & Core Read Services (`CurexMind.API/Services/*.cs`)
- **Exact File Path:** `CurexMind.API/Services/*.cs` (e.g., `PatientService.cs:329`, `DoctorService.cs:226`, `AppointmentService.cs:200`, `InvoiceService.cs:146`)
- **Line Number:** `PatientService.cs:329-330`, `ClinicService.cs:49-50`, `RoomService.cs:54-55`, `InvoiceService.cs:146-153`
- **Description:** Violating `BACKEND_RULES.md` §4.1, read-only `GET` queries omit `.AsNoTracking()`, pagination parameters lack bounds clamping (`page = 0` or `-1` throws SQL negative `OFFSET` 500 error; `pageSize = 0` overflows `totalPages` to `-2147483648`; `pageSize = 1000000` dumps full tables), several lists (`InvoiceService.GetAllInvoicesAsync`, `PaymentService.GetAllAsync`) have no pagination at all, and zero server-side caching exists.
- **Technical Explanation:** EF Core ChangeTracker snapshots every projected entity across all 21 clinical services unnecessarily. Reference data (`Clinics`, `ServiceTypes`, `MedicationCatalog`) is re-queried from SQL on every request.
- **Steps to Reproduce:** Call `GET /api/Patients?page=0&pageSize=10` (SQL negative `OFFSET` -> `500`) or inspect `.AsNoTracking` occurrences in `Services/` (only 2 total across 35 services!).
- **Expected Behavior:** `.AsNoTracking()` on all read queries (or `QueryTrackingBehavior.NoTracking` default where appropriate), clamped `page = Math.Max(1, page)` and `pageSize = Math.Clamp(pageSize, 1, 100)`, and `HybridCache`/`IMemoryCache` on static lookups.
- **Actual Behavior:** Excessive memory/GC pressure per read request and SQL 500 crashes on invalid `page` numbers.
- **Evidence:** [BACKEND_REPORT.md](../BACKEND_REPORT.md) & [PERFORMANCE_REPORT.md](../PERFORMANCE_REPORT.md) §2.4.
- **Business Impact:** Elevated RAM consumption, slower EHR/timeline reads, and trivial memory-exhaustion DoS via huge `pageSize`.
- **Recommended Solution:** Clamp pagination globally via a shared `PaginationParams` record, apply `.AsNoTracking()` across all `GET` queries, paginate `InvoiceService`/`PaymentService`, and cache reference catalogs.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `PERF-005` — High LOH Memory Allocations (`30+ MB`) Buffering Full Uploads/Downloads Into Byte Arrays
- **Issue ID:** `PERF-005`
- **Title:** Large Object Heap (LOH) Thrashing via Double In-Memory File Buffering (`MemoryStream.ToArray` & `File.ReadAllBytesAsync`)
- **Category:** Performance / Memory Management
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ImageFileService`, `PatientMedicalProfileService`
- **Exact File Path:** `CurexMind.API/Services/ImageFileService.cs`, `CurexMind.API/Services/PatientMedicalProfileService.cs`
- **Line Number:** `ImageFileService.cs:24-27`, `PatientMedicalProfileService.cs:732`
- **Description:** Uploading a 15 MB image allocates >30 MB on the .NET Large Object Heap (`CopyToAsync(MemoryStream)` + `ms.ToArray()`) solely to inspect the first 2 bytes, and downloading a 20 MB medical document buffers the entire file into a `byte[]` via `File.ReadAllBytesAsync`.
- **Technical Explanation:** Any .NET array >= `85,000` bytes lands on the Gen 2 LOH, causing expensive full blocking GC pauses and potential `OutOfMemoryException` when multiple clinicians upload/download DICOMs or PDFs concurrently.
- **Steps to Reproduce:** Inspect `ImageFileService.cs:24-27` and `PatientMedicalProfileService.cs:732`.
- **Expected Behavior:** Read magic-byte headers into a stack/pooled `byte[16]` buffer (`file.OpenReadStream().ReadExactlyAsync`) and stream downloads directly via `FileStream` (`PhysicalFile` / `File(stream, contentType)`).
- **Actual Behavior:** Multi-megabyte contiguous `byte[]` allocations per upload/download.
- **Evidence:** `ImageFileService.cs:24-26` (`using var ms = new MemoryStream(); await file.CopyToAsync(ms); var bytes = ms.ToArray();`), `PatientMedicalProfileService.cs:732`.
- **Business Impact:** Memory spikes and GC latency pauses under concurrent clinical document traffic.
- **Recommended Solution:** Read only the first 16 header bytes via `Span<byte>`/`byte[16]`, stream `file.CopyToAsync(fileStream)` directly to disk, and return `FileStream` in `DownloadDocumentAsync` (disposed automatically by ASP.NET Core `FileStreamResult`).
- **Estimated Complexity:** Low (< 2h)

---

## `DEVOPS-004` — GitHub Actions CI Skips Playwright E2E, ESLint, `tsc --noEmit`, `npm audit` & NuGet Scans; Uses `npm install`
- **Issue ID:** `DEVOPS-004`
- **Title:** Incomplete CI/CD Quality Gates Allow Broken Types, Uninstalled Linter, Failing E2E Tests, & Critical CVEs to Pass Green
- **Category:** DevOps & CI/CD
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Code & Execution Verified
- **Affected Component:** `.github/workflows/ci.yml`
- **Exact File Path:** `.github/workflows/ci.yml`
- **Line Number:** Lines `24–60`
- **Description:** The GitHub Actions workflow skips `npx tsc --noEmit`, `npm run lint`, `npx playwright test`, `npm audit`, and `dotnet list package --vulnerable`, uses non-deterministic `npm install` instead of `npm ci`, and caches against `package.json` instead of `package-lock.json`.
- **Technical Explanation:** Because `ci.yml` only runs `dotnet test` (InMemory), `vitest run` (13 shallow tests), `next build` (which ignores `e2e/`), and `docker build`, the pipeline reports green while `tsc --noEmit`, `npm run lint`, `playwright test`, and `npm audit` all fail locally with `Exit Code 1`!
- **Steps to Reproduce:** Inspect `.github/workflows/ci.yml:34-60` and compare against local `Exit Code 1` results in `TEST_RESULTS.md`.
- **Expected Behavior:** Deterministic `npm ci` cached on `package-lock.json`, mandatory `-warnaserror` / `tsc --noEmit` / `eslint` / `npm audit --audit-level=high` / `dotnet list package --vulnerable` gates, and live SQL Server + Playwright E2E CI job (`QA_RULES.md` §5.1).
- **Actual Behavior:** Broken builds, lint, E2E suites, and Critical CVEs pass CI unchallenged.
- **Evidence:** `.github/workflows/ci.yml:47-60`, `evidence/test-outputs/{frontend-typecheck,frontend-lint,playwright-e2e,npm-audit}.txt`.
- **Business Impact:** Defeats the purpose of CI/CD regression protection.
- **Recommended Solution:** Switch to `npm ci` + `CurexMind.Web/package-lock.json`, add `tsc --noEmit`, `eslint`, vulnerability audit steps, a SQL Server service container for backend integration tests, and a Playwright E2E job.
- **Estimated Complexity:** Low (< 2h)

---

## `DEVOPS-005` — Dirty Git Tree (63 Deleted Files, Edited Migration), 280MB+ Tracked Media/Uploads, & No Structured Logging
- **Issue ID:** `DEVOPS-005`
- **Title:** Unclean Git Repository State, Binary Uploads/Videos Tracked in Git, & Missing Structured Observability
- **Category:** DevOps & Operations
- **Severity:** MEDIUM
- **Confidence Level:** Confirmed — Git & Config Verified
- **Affected Component:** Git Repository, `.gitignore`, `showcase-automation/.gitignore`, `CurexMind.API` Logging
- **Exact File Path:** `.gitignore`, `showcase-automation/.gitignore`, `CurexMind.API/wwwroot/uploads/**`, `CurexMind.API/Program.cs`
- **Line Number:** `showcase-automation/.gitignore:1-3`, `Program.cs:15`
- **Description:** Working tree contains 63 unstaged `CurexMind.Frontend` deletions, 22 modified files (including a hand-edited migration), and 25 untracked files; 50+ binary `.png`/`.jpg`/`.pdf` uploads in `wwwroot/uploads/` plus `.mp4`/`.mp3` showcase media are committed to Git; and `CurexMind.API` has no structured logging (Serilog/OpenTelemetry) or metrics.
- **Technical Explanation:** Tracking mutable user upload directories (`wwwroot/uploads/**`) and multi-megabyte rendered `.mp4` videos bloats Git clone history and mixes runtime patient test artifacts with source code. Without structured JSON logging and correlation enrichment, diagnosing production incidents relies on ephemeral stdout text.
- **Steps to Reproduce:** Run `git status --short` and `git ls-files "*uploads*" "*.mp4"`.
- **Expected Behavior:** Clean atomic commits, `wwwroot/uploads/` and `showcase-automation/output/` gitignored, and structured Serilog/OpenTelemetry logging with PII redaction (`BACKEND_RULES.md` §5.2).
- **Actual Behavior:** Repository bloat, uncommitted architectural drift, and unstructured console logs.
- **Evidence:** Git status & `git ls-files` outputs captured during Phase 1 discovery.
- **Business Impact:** Merge conflicts, bloated CI checkouts, risk of committing real patient uploads, and blind production troubleshooting.
- **Recommended Solution:** Add `CurexMind.API/wwwroot/uploads/*` and `showcase-automation/output/*` to `.gitignore` (`git rm --cached`), commit clean removal of `CurexMind.Frontend/`, and integrate `Serilog.AspNetCore` / OpenTelemetry with correlation-ID enrichment.
- **Estimated Complexity:** Medium (0.5–2 days)
