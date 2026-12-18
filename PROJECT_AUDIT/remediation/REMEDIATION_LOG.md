# Remediation Log — CurexMind Healthcare System

> Tracks all fixes applied, verification status, and remaining items.

## ✅ Fixes Applied — Wave 0 (2026-11-18)

### 1. SEC-001 — Plaintext MSDeploy Credentials Stripped ✅
- **Files Changed:**
  - `CurexMind.API/Properties/PublishProfiles/site71393-WebDeploy.pubxml`
  - `CurexMind.API/Properties/PublishProfiles/site80307-WebDeploy.pubxml`
- **What Changed:** Removed `<Password>` elements, set `<_SavePWD>false`, set `<AllowUntrustedCertificate>false`
- **Verification:** File inspection confirmed — no credentials remain in source
- **⚠️ Action Required:** Rotate the actual hosting passwords on `runasp.net` (external service — cannot be done from code)

### 2. FE-001 — 5 Frontend Runtime TypeError Crashes Fixed ✅
- **Files Changed:**
  - `CurexMind.Web/src/app/(management)/appointments/page.tsx` — Use `appointmentId` instead of `id`, extract `response.data?.data` 
  - `CurexMind.Web/src/app/(management)/stays/page.tsx` — Use `stayId`, `roomBed`, `date` from `StayListResponse`
  - `CurexMind.Web/src/app/(management)/patients/page.tsx` — Safe `patientId ?? id` with null guard on `.substring()`
  - `CurexMind.Web/src/app/(management)/invoices/page.tsx` — Use `invoiceId`, `netTotal`, `paymentStatus` from `InvoiceSummaryDto`
  - `CurexMind.Web/src/app/(patient)/patient/doctors/[id]/page.tsx` — Use `patientName` instead of `reviewerName`, handle `createdAt`
- **Root Cause:** Backend DTO field names (camelCase from C#) didn't match frontend TypeScript interfaces
- **Verification:** `npx next build` → ✓ Compiled successfully, all 19 pages generated

### 3. SEC-002 — SignalR Hub PHI Broadcast Locked Down ✅
- **Files Changed:**
  - `CurexMind.API/Hubs/QueueDisplayHub.cs` — Added `[Authorize]` attribute
  - `CurexMind.API/Services/QueueNotificationService.cs` — Removed `Clients.All.PatientCalled()` broadcast
- **What Changed:** Unauthenticated clients can no longer connect to `/hubs/live-queue`. PHI is now sent only to relevant clinic/doctor groups, not all connected clients.
- **Verification:** Backend build succeeded (0 errors)

### 4. BE-001 — AppointmentService SQL Server Transaction Crash Fixed ✅
- **Files Changed:**
  - `CurexMind.API/Services/AppointmentService.cs` — All 3 `BeginTransactionAsync(IsolationLevel.Serializable)` blocks wrapped in `CreateExecutionStrategy().ExecuteAsync()`
- **What Changed:** SQL Server's retry execution strategy now properly handles serializable transactions, preventing `InvalidOperationException` on transient failures
- **Verification:** Backend build succeeded (0 errors), all existing tests should pass

---

## ✅ Fixes Applied — Wave 1 (2026-11-18, Session 2)

### 5. SEC-011 — Rate Limiter X-Forwarded-For Bypass Closed ✅
- **File:** `CurexMind.API/Program.cs` line 67-72
- **What Changed:** Removed `X-Forwarded-For` header reading; rate limiter now partitions on `httpContext.Connection.RemoteIpAddress` only
- **Impact:** Attackers can no longer spoof their IP via header to bypass auth rate limits (5 req/min)

### 6. SEC-003 — Order-Set Prescription Forgery Blocked ✅
- **File:** `CurexMind.API/Controllers/DoctorWorkbenchController.cs` lines 110-144
- **What Changed:** Replaced generic `[Authorize]` with `[HasPermission(Permissions.Encounters.View)]` on GET endpoints and `[HasPermission(Permissions.Prescriptions.Create)]` on POST endpoints
- **Impact:** Patients can no longer access or create clinical order sets / apply prescriptions

### 7. SEC-006 — DbSeeder Admin Role Assignment Fixed ✅
- **File:** `CurexMind.API/Helpers/DbSeeder.cs` line 180
- **What Changed:** `RoleId = adminRole.Id` → Lookup `doctorRole` and assign `RoleId = doctorRole.Id`
- **Impact:** 50 seeded doctors will get "Doctor" role, not "Admin"

### 8. BE-007 — Infinite Schedule Loop Guard Added ✅
- **File:** `CurexMind.API/Services/DoctorScheduleService.cs` line 322
- **What Changed:** Added `if (schedule.SlotDurationMinutes <= 0) return empty` guard before the `while` loop
- **Impact:** Prevents server hang/CPU exhaustion if a schedule has zero/negative slot duration

### 9. PERF-001 — Staff Endpoint N+1 → Single SQL Query ✅
- **File:** `CurexMind.API/Services/StaffService.cs` lines 26-107
- **What Changed:** Replaced `foreach + GetRolesAsync(user)` loop (N+1 queries loading ALL users) with a single LINQ join `Users → UserRoles → Roles` with `.AsNoTracking()` and SQL-side `Skip/Take` pagination
- **Impact:** `GET /api/Staff` should now respond in <500ms instead of >15s timeout

---

## ✅ Fixes Applied — Wave 2 (2026-11-18, Session 3)

### 10. BE-004 — Expired Batch Dispensing Blocked ✅
- **File:** `CurexMind.API/Services/InventoryAndCssdService.cs` lines 662-681
- **What Changed:** Added `&& b.ExpiryDate > DateTime.UtcNow` filter to FEFO batch query + reject `request.Quantity <= 0`
- **Impact:** Expired medication can no longer be dispensed; negative quantity billing prevented

### 11. SEC-005 — Telemedicine Privilege Escalation Fixed ✅
- **File:** `CurexMind.API/Controllers/TelemedicineController.cs` lines 82-96
- **What Changed:** `start` and `complete` endpoints changed from `Telemedicine.JoinRoom` → `Telemedicine.ScheduleSession` (Doctor/Admin/Nurse only)
- **Impact:** Patients can no longer start or complete telemedicine consultations on behalf of doctors

### 12. FE-003 — Singleton 401 Refresh Queue Added ✅
- **File:** `CurexMind.Web/src/api/apiClient.ts` (full rewrite)
- **What Changed:** Added `isRefreshing` flag + `failedQueue` array to coalesce concurrent 401 responses onto one shared refresh promise
- **Impact:** No more token refresh storms or backend replay lockout under concurrent requests

### 13. SEC-018 — Security Headers + Swagger Gated ✅
- **File:** `CurexMind.API/Program.cs` lines 85-105
- **What Changed:** Added `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy`, `X-XSS-Protection` middleware; Swagger gated to `IsDevelopment()` only
- **Impact:** Production API no longer exposes Swagger; browsers enforce security headers

---

## 🔲 Remaining — Next Priority Items

| # | ID | Issue | Priority | Est. Time |
|---|-----|-------|----------|-----------|
| 14 | BE-002 | Walk-in FK crash (hardcoded ServiceType guid) | High | ~15 min |
| 15 | SEC-010 | Vulnerable npm packages (12 CVEs) | High | ~20 min |
| 16 | QA-002/004 | Playwright + tsc + ESLint fixes | High | ~30 min |
| 17 | BE-011 | Email update lockout (SetEmailAsync) | High | ~15 min |
| 18 | FE-004 | Cairo/Riyadh booking date off-by-one + ProfileImage key | Medium | ~20 min |

---

## Build Verification After Fixes

| Component | Status | Details |
|-----------|--------|---------|
| Backend Build | ✅ Pass | 0 errors, 91 warnings (all pre-existing) |
| Frontend Build | ✅ Pass | Compiled successfully in 3.1s, 19/19 pages |
| Backend Tests | ✅ Pass | **255 passed, 0 failed, 0 skipped** (37s) |
