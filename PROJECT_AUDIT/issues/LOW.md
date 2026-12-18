# Low Severity Issues (`6` Issues)

All 6 **LOW** issues represent minor code quality, asset optimization, test hygiene, or UI polish defects.

---

## `BE-014` — 97 Build Warnings, 44KB God Services, Divergent DDI Engines, Sync-Over-Async `Main` & Missing Namespaces
- **Issue ID:** `BE-014`
- **Title:** Backend Code Hygiene — 97 Compiler Warnings (`CS8602`/`CS8618`), 44KB God Services, Duplicated DDI Rules, Sync-Over-Async `Main`, & Global Namespaces
- **Category:** Backend (Maintainability)
- **Severity:** LOW
- **Confidence Level:** Confirmed — Build & Code Verified
- **Affected Component:** `CurexMind.API` Services, Contracts, Migrations & `Program.cs`
- **Exact File Path:** `CurexMind.API/Services/EmrCdssService.cs`, `Program.cs`, `Controllers/AppointmentsController.cs`, `Services/DashboardService.cs`
- **Line Number:** `EmrCdssService.cs:804-824`, `EmpiAndPortalService.cs:450`, `LaboratoryService.cs:477`, `RadiologyService.cs:415`, `Program.cs:13, 114`
- **Description:** `dotnet build CurexMind.sln -c Release` emits **97 compiler warnings** (violating `BACKEND_RULES.md` §7 zero-warning rule, including nullable dereference warnings `CS8602` in 4 services), 6 services exceed 30–44 KB, DDI rules are copy-pasted across 3 services, `Program.Main` uses `.GetAwaiter().GetResult()`, 4 `Common/*Validator` classes overwrite each other on `IFormFile` in DI, and `AppointmentsController`/`DashboardService`/`Contracts/Users/*` omit `namespace` declarations.
- **Technical Explanation:** Unresolved `CS8602` warnings point to real potential `NullReferenceException`s when optional navigations are null; synchronous `.GetAwaiter().GetResult()` blocks thread-pool startup; and divergent DDI tables create inconsistent medication alerts across Encounter, EMR, and Pharmacy modules.
- **Steps to Reproduce:** Run `dotnet build CurexMind.sln -c Release` and inspect the 97 warnings in `evidence/test-outputs/dotnet-build-release.txt`.
- **Expected Behavior:** `0 Warning(s)`, `async Task Main`, explicit namespaces on all types, decomposed domain services, and a single shared `IMedicationSafetyEngine`.
- **Actual Behavior:** 97 build warnings, monolithic service files, dead validators/contracts, and global namespace pollution.
- **Evidence:** `evidence/test-outputs/dotnet-build-release.txt` (`97 Warning(s), 0 Error(s)`).
- **Business Impact:** Higher maintenance cost, subtle null-reference bugs, and inconsistent DDI warnings.
- **Recommended Solution:** Fix nullable annotations/guards (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`), change `Main` to `async Task Main`, add missing namespaces, remove dead `IFormFile` validators, and extract a single `IMedicationSafetyEngine`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `QA-006` — Integration Tests Pollute `wwwroot/uploads/patient-documents/` with 40 PDFs & Stale Doc Test Counts
- **Issue ID:** `QA-006`
- **Title:** `PatientMedicalProfileIntegrationTests` Pollutes Production `wwwroot/uploads/` with Orphaned PDFs & Documentation Reports Stale Test Counts
- **Category:** QA & Automated Testing
- **Severity:** LOW
- **Confidence Level:** Confirmed — Runtime & Repo Verified
- **Affected Component:** `PatientMedicalProfileIntegrationTests.cs`, `README.md`, `docs/*`
- **Exact File Path:** `CurexMind.Tests/Integration/PatientMedicalProfileIntegrationTests.cs`, `README.md`, `docs/migration/task-005-nextjs-migration-report.md`, `docs/production/task-006-production-readiness-report.md`
- **Line Number:** `PatientMedicalProfileIntegrationTests.cs:216-257`, `README.md:7, 50`, `task-005:87`, `task-006:23-26`
- **Description:** Running `dotnet test` writes 35-byte dummy PDFs directly into `CurexMind.API/wwwroot/uploads/patient-documents/` without temporary directory isolation or teardown cleanup (leaving 40 `.pdf` files on disk), while `README.md` and `docs/*` claim `"103 xUnit Tests"` / `"28 Web Vitest Tests"` / `"Preserved CurexMind.Frontend"` that diverge from reality (`255` xUnit, `13` Vitest, `CurexMind.Frontend` deleted).
- **Technical Explanation:** `CustomWebApplicationFactory` leaves `IWebHostEnvironment.WebRootPath` pointing at the real `CurexMind.API/wwwroot` folder during integration tests.
- **Steps to Reproduce:** Run `dotnet test` and check newly created 35-byte `.pdf` files in `CurexMind.API/wwwroot/uploads/patient-documents/`.
- **Expected Behavior:** `CustomWebApplicationFactory` redirects upload/webroot paths to an isolated `Path.GetTempPath()` directory deleted on `Dispose()`, and documentation reflects real test counts.
- **Actual Behavior:** Source tree accumulates untracked test PDFs on every test run, and docs contain copy-pasted metrics.
- **Evidence:** 40 × 35-byte `.pdf` files in `CurexMind.API/wwwroot/uploads/patient-documents/`; `README.md:50`.
- **Business Impact:** Workspace/Git pollution and misleading engineering handoff documentation.
- **Recommended Solution:** Override `WebRootPath` / storage root in `CustomWebApplicationFactory` to a disposable temp folder, purge dummy PDFs from `wwwroot`, and update `README.md` + `docs/*`.
- **Estimated Complexity:** Low (< 2h)

---

## `UX-006` — Duplicate `"CurexMind"` Brand Text, Bidi-Scrambled RTL Copyright, Redundant Sort Option & 4px Icons
- **Issue ID:** `UX-006`
- **Title:** Minor UI Typography, Copy & Icon Polish Issues Across Landing, Login & Patient Portal
- **Category:** UI/UX
- **Severity:** LOW
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** `src/app/page.tsx`, `login/page.tsx`, `(patient)/layout.tsx`, `patient/page.tsx`, `patient/appointments/page.tsx`
- **Exact File Path:** `CurexMind.Web/src/app/page.tsx`, `(auth)/login/page.tsx`, `(patient)/layout.tsx`, `(patient)/patient/page.tsx`
- **Line Number:** `(patient)/layout.tsx:223`, `patient/page.tsx:265-275`, `login/page.tsx:140-175`
- **Description:** Live visual audit identified several minor UI defects: `"CurexMind"` brand text renders twice next to the logo on `/`, RTL footer copyright scrambles visually as `.CurexMind. All rights reserved 2026 ©` (`step_78.png`), `/login` email/password prefix icons render ~4px wide due to padding squeeze, `/patient` sort select duplicates `"أعلى تصنيف"` and `"الأعلى تقييماً"`, and `/patient/appointments` `h1` `"مواعيدي"` descender slightly touches its subtitle.
- **Technical Explanation:** Unwrapped LTR English punctuation inside an RTL container triggers Unicode BiDi reordering; constrained icon container padding shrinks SVG bounding boxes on `/login`.
- **Steps to Reproduce:** Inspect `http://127.0.0.1:5500/`, `/login`, and `/patient` footer (`step_78.png`).
- **Expected Behavior:** Clean single brand lockup, localized or `dir="ltr"`-isolated copyright text, crisp `18px–20px` input icons (`shrink-0`), deduplicated sort options, and `mb-2` heading spacing.
- **Actual Behavior:** Minor visual clutter and BiDi punctuation reversal.
- **Evidence:** `evidence/screenshots/step_78.png`, live browser audit sections 2 & 4.
- **Business Impact:** Detracts slightly from the intended `"Clinical Luxury & Clarity"` visual standard.
- **Recommended Solution:** Wrap LTR strings in `<bdi>` / translate copyright to Arabic, add `w-5 h-5 shrink-0` to `/login` icons, remove the duplicate sort `<option>`, and deduplicate the Landing brand text.
- **Estimated Complexity:** Low (< 2h)

---

## `A11Y-005` — `<html lang>` Attribute Mismatch on Single-Language Pages & Missing `tablist`/`alert` ARIA Roles
- **Issue ID:** `A11Y-005`
- **Title:** Mismatched `lang` Attribute on Single-Language Pages & Missing `role="tablist"` / `role="alert"` Semantics (WCAG 3.1.2, 4.1.3)
- **Category:** Accessibility
- **Severity:** LOW
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Single-Language Forms/Subpages, Appointment Filter Tabs, & Form Error Banners
- **Exact File Path:** `CurexMind.Web/src/app/(patient)/patient/appointments/page.tsx`, `(auth)/{login,register}/page.tsx`
- **Line Number:** `patient/appointments/page.tsx:196-219`, `login/page.tsx:125-133`
- **Description:** Until `UX-001` is resolved, English forms render under `<html lang="ar">` without `lang="en"` (and Arabic patient subpages under `<html lang="en">` without `lang="ar"`), appointment filter tabs omit `role="tablist"`/`role="tab"`/`aria-selected`, and inline form error banners omit `role="alert"`.
- **Technical Explanation:** Screen-reader speech synthesizers select pronunciation rules from the nearest `lang` ancestor, mispronouncing mismatched language blocks, while dynamic validation errors without `role="alert"` are not announced automatically on submit.
- **Steps to Reproduce:** Inspect `patient/appointments/page.tsx:196-219` and `login/page.tsx:125-133`.
- **Expected Behavior:** Accurate `lang` attributes via full localization (`UX-001`), `role="tablist"`/`role="tab"`/`aria-selected` on tab bars, and `role="alert"` on error callouts.
- **Actual Behavior:** Missing status-message announcements and tab state semantics.
- **Evidence:** `patient/appointments/page.tsx:196-219`.
- **Business Impact:** Degraded screen-reader navigation and silent form validation errors.
- **Recommended Solution:** Add `role="alert"` to error banners, `role="tablist"` + `role="tab"` + `aria-selected` to tab controls, and complete full i18n parity (`UX-001`).
- **Estimated Complexity:** Low (< 2h)

---

## `PERF-006` — Render-Blocking Google Fonts CSS `@import`, `images.unoptimized: true` & Unsplit Client Bundles
- **Issue ID:** `PERF-006`
- **Title:** Render-Blocking External Google Fonts `@import`, Disabled Image Optimization, & Unoptimized 280 KB Logo
- **Category:** Performance (Frontend Web Vitals)
- **Severity:** LOW
- **Confidence Level:** Confirmed — Build & Code Verified
- **Affected Component:** `globals.css`, `next.config.ts`, `public/curexmind_logo.png`
- **Exact File Path:** `CurexMind.Web/src/app/globals.css`, `CurexMind.Web/next.config.ts`, `CurexMind.Web/public/`
- **Line Number:** `globals.css:1`, `next.config.ts:6-8`
- **Description:** `globals.css:1` fetches `Cairo`, `Tajawal`, and `Inter` (weights `300..900`) via a render-blocking CSS `@import url('https://fonts.googleapis.com/...')`, `next.config.ts` disables image optimization (`unoptimized: true`), raw `<img>` serves a `280 KB` PNG logo for a `40×40px` header icon, and leftover `vite.svg`/`react.svg` remain in `public/`.
- **Technical Explanation:** CSS `@import` serializes network font discovery (hurting FCP/LCP) and fails completely in offline/intranet hospital deployments; shipping `sweetalert2` statically in every route inflates login/register First Load JS to `154 kB`.
- **Steps to Reproduce:** Inspect `CurexMind.Web/src/app/globals.css:1`, `next.config.ts:6-8`, and `evidence/test-outputs/frontend-build.txt`.
- **Expected Behavior:** Self-hosted `next/font/google` (`Cairo` + `Inter`, subset weights `400,600,700`), optimized `<Image>` / SVG logo (`< 15 KB`), dynamic import of `sweetalert2` on action, and removal of unused Vite SVGs.
- **Actual Behavior:** Render-blocking external font chain, oversized PNG asset, and `151–154 kB` route bundles.
- **Evidence:** `globals.css:1`, `next.config.ts:7`, `public/curexmind_logo.png` (`280,574 bytes`).
- **Business Impact:** Slower First Contentful Paint on mobile networks and broken typography on intranet-isolated hospital LANs.
- **Recommended Solution:** Migrate fonts to `next/font/google` in `src/app/layout.tsx`, compress/convert `curexmind_logo.png` to SVG/WebP, lazy-load `sweetalert2`, and delete `public/vite.svg` & `public/react.svg`.
- **Estimated Complexity:** Low (< 2h)

---

## `DEVOPS-006` — Broken `showcase-automation` Scripts (Empty `package.json` Deps, `btoa()` Arabic Crash, Global `pip install`)
- **Issue ID:** `DEVOPS-006`
- **Title:** `showcase-automation` Scripts Lack Declared Dependencies, Crash on Arabic `btoa()`, & Run Unsolicited `pip install`
- **Category:** DevOps & Tooling
- **Severity:** LOW
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `showcase-automation/**`
- **Exact File Path:** `showcase-automation/package.json`, `scripts/record-desktop.ts`, `scripts/record-mobile.ts`, `scripts/record-standalone.mjs`, `scripts/generate-voiceover.py`
- **Line Number:** `package.json:1-12`, `record-desktop.ts:45, 71-78`, `generate-voiceover.py:14`
- **Description:** `showcase-automation/package.json` declares `playwright test` scripts with zero dependencies; `record-*.ts` calls `btoa(JSON.stringify({ fullName: 'د. محمد المشرف...' }))` (which throws `InvalidCharacterError` on Unicode Arabic text) and seeds invalid `'mock.valid.token'`; and `generate-voiceover.py` runs `pip install edge-tts` directly into the user's global Python interpreter.
- **Technical Explanation:** Browser/Node `btoa()` only accepts Latin1 (`0x00–0xFF`) characters; Arabic code points throw `DOMException`.
- **Steps to Reproduce:** Inspect `showcase-automation/package.json` and `scripts/record-desktop.ts:71-78`.
- **Expected Behavior:** Self-contained `devDependencies` (`@playwright/test`), `Buffer.from(json, 'utf8').toString('base64url')` encoding, and a `requirements.txt` documented for virtualenv setup instead of auto-running `pip install`.
- **Actual Behavior:** Broken standalone Playwright scripts and side-effectful Python package installation.
- **Evidence:** `showcase-automation/scripts/record-desktop.ts:71-78`, `generate-voiceover.py:14`.
- **Business Impact:** Demo/showcase automation fails on clean developer machines.
- **Recommended Solution:** Declare `@playwright/test` in `showcase-automation/package.json`, replace `btoa(...)` with UTF-8 base64url encoding, and replace `subprocess.check_call(["pip", "install", ...])` with a `requirements.txt` check.
- **Estimated Complexity:** Low (< 2h)
