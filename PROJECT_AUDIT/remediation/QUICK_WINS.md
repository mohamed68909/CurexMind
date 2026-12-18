# High-Impact Quick Wins (Each Under 2 Hours)

The following **18 fixes** each require minimal code changes (`5–90 minutes`) while eliminating Critical/High outages, security holes, and runtime crashes immediately:

1. **Fix All 5 Frontend Runtime `TypeError` Crashes (`FE-001` — ~60 min):**
   - `appointments/page.tsx:39`: Change `response.data?.items ?? response.data ?? []` to `response.data?.data ?? response.data?.items ?? []` and use `app.appointmentId ?? app.id`.
   - `stays/page.tsx:32`: Read `response.data?.stays ?? response.data?.items ?? []` and map `stay.stayId`, `stay.roomBed`, `stay.date`.
   - `patients/page.tsx:258`: Read `(patient.patientId ?? patient.id ?? '').substring(0, 5)`.
   - `invoices/page.tsx:125`: Read `(inv.invoiceId ?? inv.id ?? '').substring(0, 8)` and `inv.netTotal ?? inv.amountEGP`.
   - `patient/doctors/[id]/page.tsx:242`: Read `(rev.patientName ?? rev.reviewerName ?? 'P').substring(0, 2)`.

2. **Stop `AppointmentService` SQL Server 500 Crashes (`BE-001` — ~20 min):**
   - Wrap the 3 `BeginTransactionAsync(IsolationLevel.Serializable)` blocks in `AppointmentService.cs` (`lines 40, 116, 388`) inside `await _context.Database.CreateExecutionStrategy().ExecuteAsync(async () => { ... })`.

3. **Fix `GET /api/Staff` >15s Timeout (`PERF-001` — ~30 min):**
   - Replace the `foreach` + `_userManager.GetRolesAsync(user)` loop in `StaffService.cs:59-98` with a single `.AsNoTracking()` LINQ join over `_context.Users`, `_context.UserRoles`, and `_context.Roles` paginated via SQL `.Skip().Take()`.

4. **Close Rate-Limiter `X-Forwarded-For` Spoofing Bypass (`SEC-011` — ~15 min):**
   - In `Program.cs:70`, stop reading raw `httpContext.Request.Headers["X-Forwarded-For"]` inside `AuthLimiter`; partition on `httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"`.

5. **Lock Down SignalR PHI Broadcast (`SEC-002` — ~20 min):**
   - Add `[Authorize]` to `QueueDisplayHub.cs:5` and delete `await _hubContext.Clients.All.PatientCalled(payload);` at `QueueNotificationService.cs:32`.

6. **Lock Down Order-Set Prescription Forgery & Infinite Schedule Loop (`SEC-003`, `BE-007` — ~25 min):**
   - Add `[HasPermission(Permissions.Prescriptions.Create)]` / `[HasPermission(Permissions.Encounters.View)]` to `DoctorWorkbenchController.cs:110-145` & `EmrCdssController.cs:193`.
   - Add `if (schedule.SlotDurationMinutes <= 0) continue;` in `DoctorScheduleService.cs:324` + `UpdateDoctorScheduleRequestValidator`.

7. **Block Expired Batch Dispensing & Negative Consumption Billing (`BE-004` — ~15 min):**
   - Add `&& b.ExpiryDate > DateTime.UtcNow` to `InventoryAndCssdService.cs:677` (and `PharmacyService` FEFO) and reject `request.Quantity <= 0`.

8. **Fix Telemedicine Patient Privilege Escalation (`SEC-005` — ~20 min):**
   - Guard `TelemedicineController.cs:82-108` (`start` and `complete`) with a Doctor-only permission instead of `Telemedicine.JoinRoom`.

9. **Fix `DbSeeder.cs:180` Granting 50 Doctors `Admin` (`SEC-006` — ~10 min):**
   - Change `RoleId = adminRole.Id` to `RoleId = doctorRole.Id` in `DbSeeder.cs:180` and restrict `SeedController.cs:36` to `_environment.IsDevelopment()`.

10. **Upgrade Vulnerable Next.js & npm Packages (`SEC-010` — ~20 min):**
    - Run `npm audit fix` (and bump `next` to latest patched 15.x release) inside `CurexMind.Web`.

11. **Remove Exposed Passwords from `.pubxml` & Harden `.dockerignore` (`SEC-001`, `DEVOPS-002` — ~20 min):**
    - Rotate `site71393`/`site80307` passwords, strip `<Password>` from `PublishProfiles/*.pubxml`, and create `CurexMind.Web/.dockerignore`.

12. **Add Singleton `401` Refresh Queue in `apiClient.ts` (`FE-003` — ~30 min):**
    - Coalesce concurrent `401` responses onto one shared `refreshPromise` in `src/api/apiClient.ts` and preserve valid `refreshToken`s in `authStore.initialize()`.

13. **Fix Walk-In Registration SQL Server FK Crash (`BE-002` — ~15 min):**
    - Lookup the default `"Consultation"` `ServiceType.Id` in `ReceptionistWorkflowService.cs:250` instead of leaving `ServiceTypeId = Guid.Empty`.

14. **Fix Playwright E2E Crash, `tsc --noEmit` & Missing ESLint (`QA-002`, `QA-004` — ~30 min):**
    - Change `expect(page.locator('text=لوحة التحكم')).first()` to `expect(page.locator('text=لوحة التحكم').first())` at `e2e/management.spec.ts:26`, use `getByText('الفلاتر', { exact: true })` at `e2e/patient.spec.ts:16`, and install `eslint` + `eslint-config-next`.

15. **Add Security Headers, Gate Production Swagger & Add Non-Root Docker User (`SEC-018`, `DEVOPS-003` — ~25 min):**
    - Wrap `UseSwagger()` in `if (app.Environment.IsDevelopment())`, add `X-Content-Type-Options: nosniff` + `X-Frame-Options: DENY` + `Referrer-Policy` middleware, and add `USER $APP_UID` + `/health` to `CurexMind.API/Dockerfile` / `Program.cs`.

16. **Fix Email Update Lockout (`BE-011` — ~15 min):**
    - Replace `user.Email = request.Email.Trim()` with `await _userManager.SetEmailAsync(user, request.Email.Trim())` in `PatientService.cs:219` and `DoctorService.cs:281`.

17. **Fix Cairo/Riyadh Off-by-One Booking Date & `'ProfileImage'` Upload Key (`FE-004` — ~20 min):**
    - Pass `form.date` (`"YYYY-MM-DD"`) without `setHours(0,0,0,0).toISOString()` in `patient/book/page.tsx:140`, and change `'ProfileImageUrl'` to `'ProfileImage'` in `patients/add:125` & `patients/edit/[id]:112`.

18. **Stream Uploads/Downloads Without 30 MB LOH Arrays (`PERF-005` — ~20 min):**
    - Read only `byte[16]` from `file.OpenReadStream()` in `ImageFileService.cs:24` and return `FileStream` in `PatientMedicalProfileService.cs:732`.
