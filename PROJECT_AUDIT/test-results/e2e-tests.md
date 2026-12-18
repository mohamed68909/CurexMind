# End-to-End (Playwright) & Live Browser Verification Results

## 1. Automated Playwright E2E Suite (`CurexMind.Web/e2e/*.spec.ts`) — **FAILED**
- **Command:** `PLAYWRIGHT_TEST_BASE_URL=http://localhost:5173 npx playwright test --project=chromium --reporter=list`
- **Result:** **9 Total | 7 Passed | 2 Failed** (`21.9s`, **Exit Code `1`**)
- **Raw Output:** `../evidence/test-outputs/playwright-e2e.txt`

| Spec File | Test Case | Result | Details |
|---|---|:---:|---|
| `e2e/auth.spec.ts:4` | Landing page renders branding & CTAs | PASS (`18.6s`) | Checks title & login link |
| `e2e/auth.spec.ts:11` | Login page displays validation for empty fields | PASS (`18.2s`) | Checks `input[type="email"]` visibility |
| `e2e/auth.spec.ts:23` | Unauthorized page displays warning & redirect | PASS (`15.7s`) | Checks `/unauthorized` |
| `e2e/i18n.spec.ts:4` | Toggles language and updates `<html dir lang>` | PASS (`19.3s`) | Uses fragile `if (await langBtn.isVisible())` guard |
| `e2e/i18n.spec.ts:19` | Toggles dark mode and persists theme | PASS (`16.2s`) | Uses fragile `if (await themeBtn.isVisible())` guard |
| **`e2e/management.spec.ts:24`** | **Dashboard renders KPI metrics & nav links** | **FAIL (`16.6s`)** | **`TypeError: (0 , _test.expect)(...).first is not a function` at line `26:52`** |
| `e2e/management.spec.ts:31` | Patients list loads heading & add trigger | PASS (`18.1s`) | Passed only because fake JWT failed API auth before `200 OK` list crash! |
| **`e2e/patient.spec.ts:13`** | **Patient home directory loads doctor cards & search** | **FAIL (`18.7s`)** | **`strict mode violation: locator('text=الفلاتر') resolved to 2 elements` at line `16:48`** |
| `e2e/patient.spec.ts:19` | Patient appointments renders tabs & buttons | PASS (`17.2s`) | Static heading/tab button check |

---

## 2. Live Authenticated End-to-End Browser Audit (`http://127.0.0.1:5500` + `http://localhost:5252`)

A 102-step live Chromium inspection was conducted across real authenticated `Admin` (`Admin@mohamed.com`) and `Patient` (`Patient@mohamed.com`) sessions (non-destructive: zero mutating submissions). **52 screenshots** are stored in `../evidence/screenshots/`:

| Workflow / Screen | Tested Viewports | Result | Key Verified Behavior |
|---|---|:---:|---|
| Landing (`/`), RTL/LTR & Dark Mode | `1440x900`, `375x812` | Partial | Desktop Light/Dark/LTR work; Mobile `375x812` overflows `"تسجيل الموظفين"` to `x: -123.2px` (`UX-003`). |
| Admin Login (`/login` -> `/dashboard`) | `1440x900`, `375x812` | Pass (with issues) | Logs in cleanly; `/dashboard` renders 301 patients & 141 unpaginated invoices (`step_29.png`); Bell & Logout revoke missing (`FE-010`, `SEC-017`). |
| **Patients Directory (`/patients`)** | `1440x900`, `375x812` | **CRASH (`FE-001`)** | Crashes on `200 OK`: `Cannot read properties of undefined (reading 'substring')` (`patient.id`). |
| **Appointments List (`/appointments`)** | `1440x900` | **CRASH (`FE-001`)** | Crashes on `200 OK`: `appointments.map is not a function` (`step_35.png`). |
| **Inpatient Stays (`/stays`)** | `1440x900` | **CRASH (`FE-001`)** | Crashes on `200 OK`: `stays.map is not a function` (`step_44.png`). |
| **Invoices List (`/invoices`)** | `1440x900` | **CRASH (`FE-001`)** | Crashes on `200 OK`: `Cannot read properties of undefined (reading 'substring')` (`inv.id`, `step_50.png`). |
| Management Add Forms (`/*/add`) | `1440x900` | Partial (`UX-001`) | Render 100% English LTR inside Arabic shell (`step_33.png`, `step_52.png`); `/invoices/add` clips `"Wa"` & shows HVAC service types. |
| Patient Directory (`/patient`) | `1440x900`, `375x812` | Partial | Loads doctors; dark mode header low-contrast (`step_99_shot_1_patient_desktop_dark.png`); `"Visit Type"` filter dead (`FE-010`). |
| **Doctor Profile (`/patient/doctors/[id]`)** | `1440x900` | **CRASH (`FE-001`)** | Crashes on `200 OK`: `Cannot read properties of undefined (reading 'substring')` (`rev.reviewerName`). |
| Patient Appointments & Book UI | `1440x900` | Partial | Renders UI in hardcoded Arabic (`UX-001`); booking summary stacks below form on desktop (`step_84_shot_1_patient_book_top.png`). |
