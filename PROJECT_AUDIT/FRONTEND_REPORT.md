# Phase 3 — Frontend Architecture & Engineering Audit Report

**Frontend Score:** **28 / 100**  
**Audited Scope:** `CurexMind.Web` (44 source, store, API, config, unit test, and E2E files)  
**Total Frontend Issues:** **10** (`3 Critical`, `4 High`, `3 Medium`)

---

## 1. Critical Runtime Crashes Verified in Live Browser (`FE-001`)

Although `npm run build` succeeds because responses are untyped or cast via `any`, **live browser execution at `http://127.0.0.1:5500` against `http://localhost:5252` proved that 5 primary screens crash immediately upon `200 OK` API responses**:

| Route | Exact File & Line | Live Browser Runtime Error | Root Contract Mismatch (`CurexMind.Web` vs `CurexMind.API`) | Screenshot Evidence |
|---|---|---|---|---|
| `/patients` | `src/app/(management)/patients/page.tsx:258` | `TypeError: Cannot read properties of undefined (reading 'substring')` | Reads `patient.id.substring(0, 5)`; API `PatientListResponse` returns `patientId` (links also point to `/patients/undefined`). | `evidence/screenshots/step_31.png` |
| `/appointments` | `src/app/(management)/appointments/page.tsx:39, 149` | `TypeError: appointments.map is not a function` | `response.data?.items ?? response.data` resolves to wrapper object `{ data: [...], totalCount }`; also reads `app.id` (`appointmentId`) & string `status` (API returns integer `1..4`). | `evidence/screenshots/step_35.png` |
| `/stays` | `src/app/(management)/stays/page.tsx:32, 143` | `TypeError: stays.map is not a function` | `response.data?.items ?? response.data` resolves to `{ totalCount, stays: [...] }`; items return `stayId`, `roomBed`, `date` instead of `id`, `roomNumber`, `startDate`. | `evidence/screenshots/step_44.png` |
| `/invoices` | `src/app/(management)/invoices/page.tsx:125` | `TypeError: Cannot read properties of undefined (reading 'substring')` | Reads `inv.id.substring(0, 8)`, `inv.amountEGP`, `inv.status`; API `InvoiceSummaryDto` returns `invoiceId`, `netTotal`, `paymentStatus`. | `evidence/screenshots/step_50.png` |
| `/patient/doctors/[id]` | `src/app/(patient)/patient/doctors/[id]/page.tsx:242` | `TypeError: Cannot read properties of undefined (reading 'substring')` | Reads `rev.reviewerName.substring(0, 2)`; API `ReviewResponse` returns `patientName` (`id: 00635742-...` has 9 seeded reviews). | `evidence/screenshots/step_73.png` |

---

## 2. Silent Error Swallowing, Fake Confirmations & Contract Drift (`FE-002`, `FE-004`)

1. **Deceptive "Success" Alerts on Failed Medical Actions (`FE-002` — CRITICAL):**
   - **Bed Discharge (`stays/page.tsx:65-79`):** Calls `PUT /api/Stay/${id}/checkout` (a **non-existent backend route** -> 404/405), catches the failure, and shows a green `Swal.fire('Success!', 'Discharge registered.', 'success')` modal while the inpatient stay remains active in SQL!
   - **Patient Appointment Cancellation (`patient/appointments/page.tsx:126-149`):** Catches `DELETE /api/Appointments/${id}` failures, saves the ID in `localStorage('cancelled_appts')`, mutates local state to `'Cancelled'`, and displays `"تم إلغاء الموعد بنجاح"` while the doctor's slot stays booked!
   - **Fabricated Fallback Entities:** On API error, `patient/book/page.tsx:84-94` invents `'سارة محمد'` (`200 جنيه`), `patient/payment/[id]/page.tsx:61-70` invents `'Dr. Ahmed Hassan'`, and `patient/appointments/page.tsx:52-61` falls back to `GET /api/Patients?page=1&pageSize=1` (another patient's ID!).
2. **Severe API Field, Route, Multipart & Timezone Drift (`FE-004` — HIGH):**
   - `patients/add/page.tsx:125` & `patients/edit/[id]/page.tsx:112` append `'ProfileImageUrl'` instead of `'ProfileImage'` (`PatientRequestDto.cs:13`), silently dropping 100% of uploaded patient photos; `patients/add:113` generates Arabic usernames rejected by ASP.NET Identity.
   - `patients/[id]/page.tsx:48, 175, 229` calls non-existent `GET /api/Invoices/patient/${id}` (404) and links to `/management/appointments/add` & `/management/invoices/add` (404 — `(management)` is a route group!).
   - `patient/book/page.tsx:140-150` runs `new Date(form.date); d.setHours(0,0,0,0); d.toISOString()` — in `UTC+2`/`UTC+3` (Cairo/Riyadh), local midnight converts to `22:00Z` **the previous calendar day**, booking the wrong day or failing past-date validation!
   - Enum mismatches corrupt `appointments/add` (`Cancelled=2` maps to backend `Waiting=2`), `stays/add` (`Emergency=3` out of range), and `patient/payment/[id]` (`Card=0` invalid, `Wallet=2` maps to `CreditCard=2`, `Instapay=1` maps to `Cash=1`).

---

## 3. State Management, Auth Interceptor, Role Routing & Next.js Architecture

1. **401 Refresh-Token Race Triggers Replay Lockout (`FE-003` — CRITICAL):**
   - Contrary to `FRONTEND_RULES.md` §5.2, `src/api/apiClient.ts:25-51` implements **zero request queuing** (`isRefreshing` / `failedQueue` is absent). When pages like `patients/[id]` fire 2–3 concurrent requests with an expired JWT, multiple simultaneous `POST /api/Auth/refresh-token` calls send the same `refreshToken`. `AuthService.cs:152-161` flags the second call as a replay attack and **revokes all active refresh tokens for the user**, logging them out! Furthermore, `authStore.ts:127-145` deletes `refreshToken` on page reload whenever the access token is expired.
2. **Broken Role Routing & Staff Lockouts (`FE-005` — HIGH):**
   - `login/page.tsx:67` routes `Manager` to `/dashboard`, where `(management)/layout.tsx:52` (`allowedRoles={['Admin', 'Receptionist', 'Doctor']}`) immediately redirects `Manager` to `/unauthorized`!
   - `Receptionist` and `Doctor` are routed to `/dashboard`, where `[Authorize(Roles = "Admin")]` returns **403 Forbidden** (`Doctor` also has zero clinical UI).
   - `Nurse`, `Pharmacist`, `LabTechnician`, and `Accountant` fall into `else router.push('/patient')`!
   - Landing & `/register` advertise `"تسجيل الموظفين" / "Receptionist Registration"`, while `/api/Auth/sign-up` exclusively registers `Patient` accounts.
3. **Missing `middleware.ts`, Client-Only Anti-Pattern & 44 `any` Violations (`FE-007`, `FE-008`, `FE-009`):**
   - Zero `src/middleware.ts`; `ProtectedRoute.tsx:54-62` renders `<>{children}</>` and triggers API calls before its `useEffect` redirect runs (and uses `window.atob()` at line 36, crashing on UTF-8 Arabic claims).
   - **19 of 19 `page.tsx` files** start with `'use client';` (violating `FRONTEND_RULES.md` §2.1), with zero `error.tsx` / `loading.tsx` boundaries (so crashes kill the entire viewport).
   - **44 explicit `any` occurrences** exist across `src/` (violating `FRONTEND_RULES.md` §4.1 Zero `any` Policy).
4. **Dead Controls & 70% Missing Hospital UI (`FE-006`, `FE-010`):**
   - Export CSV (`patients/page.tsx:137`), Export PDF (`invoices/page.tsx:153`), and both Notification Bells have no `onClick`; `/patient` `"Visit Type"` buttons (`All`, `In-Person`, `Online`) write to unused `gender` state (`patient/page.tsx:191-225`); client search only filters the 10 currently loaded rows; and **22 of 32 backend controllers** have zero UI.
