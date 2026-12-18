# High Severity Issues (`30` Issues)

All 30 **HIGH** issues represent major functional, security, clinical workflow, database, accessibility, QA, performance, or deployment problems with significant operational impact.

> **Redaction Notice:** Sensitive credentials and hashes are redacted as `[REDACTED]`.

---

## `SEC-011` — `AuthLimiter` Brute-Force Rate Limit Trivially Bypassed via Spoofed `X-Forwarded-For` Header
- **Issue ID:** `SEC-011`
- **Title:** `AuthLimiter` Brute-Force Protection Bypassed by Spoofing `X-Forwarded-For` Header
- **Category:** Security (OWASP A07 — Authentication Failures)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Runtime Verified
- **Affected Component:** `Program.cs` Rate Limiting Pipeline
- **Exact File Path:** `CurexMind.API/Program.cs`
- **Line Number:** Lines `67–92`
- **Description:** Any attacker can send unlimited password-guessing or token-refresh requests by rotating the `X-Forwarded-For` HTTP header on each request.
- **Technical Explanation:** `AuthLimiter` (`lines 70-72`) partitions its 5 req/min fixed window directly on `httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()` without restricting `ForwardedHeadersOptions.KnownProxies`/`KnownNetworks` or partitioning by target account email. Additionally, `/api/Auth/revoke-refresh-token` and `/api/Accounts/change-password` have no rate limiter.
- **Steps to Reproduce:** Send 8 rapid `POST /api/Auth/sign-in` requests with distinct `X-Forwarded-For: 198.51.100.{1..8}` headers vs. 6 requests with a static IP.
- **Expected Behavior:** Rate limiter ignores untrusted client `X-Forwarded-For` headers and throttles at request #6 (`429 Too Many Requests`).
- **Actual Behavior:** Live test confirmed static IP triggered `429` on request #6 (`401, 401, 401, 401, 401, 429`), whereas 8 spoofed requests all returned `401` (`0` throttled).
- **Evidence:** `evidence/test-outputs/live-api-authenticated-probes.txt`, `Program.cs:70-72`.
- **Business Impact:** Enables high-speed automated credential stuffing and brute-force attacks against staff and patient accounts.
- **Recommended Solution:** Partition rate limits on `httpContext.Connection.RemoteIpAddress` (after strictly configured `KnownProxies`) combined with normalized target email, and apply rate limits to `change-password` and `revoke-refresh-token`.
- **Estimated Complexity:** Low (< 2h)

---

## `SEC-012` — Clinical Licensing & SoD Violations (`LabTechnician` Signs Rad/Path; Self-Approval of ASP/PO; `Receptionist` EHR)
- **Issue ID:** `SEC-012`
- **Title:** Dangerous Clinical Licensing & Segregation-of-Duties Violations in `Permissions.cs` & Services
- **Category:** Security (OWASP A01 / Clinical Governance)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Role-Permission Matrix & Clinical Approval Workflows
- **Exact File Path:** `CurexMind.API/Abstractions/Consts/Permissions.cs`, `Services/QualityAndSafetyService.cs`, `Services/InventoryAndCssdService.cs`
- **Line Number:** `Permissions.cs:334, 370, 390, 440-443, 458, 469`; `QualityAndSafetyService.cs:338-367`; `InventoryAndCssdService.cs:279-299`
- **Description:** Role permissions violate medical licensing laws and segregation of duties: `LabTechnician` can sign final Radiology CT/MRI reports, self-verify Pathology, and delete any patient document; Doctors can self-approve restricted antibiotics; Managers/Accountants can self-approve POs; and `Receptionist` can view full confidential SOAP EHRs.
- **Technical Explanation:** `Permissions.cs:440-443` grants `LabTechnician` `Patients.ManageDocuments`, `Laboratory.Verify`, and `Radiology.Report/Addendum/AcknowledgeCritical`. `Quality.ManageAsp` covers both requesting and approving restricted antibiotics with zero `specialistUserId != requesterId` check, and `ApprovePurchaseOrderAsync` lacks `CreatedById != approverUserId`. `Permissions.cs:390` grants `Receptionist` `MedicalRecords.View` (directly violating `SECURITY_RULES.md` §1.1).
- **Steps to Reproduce:** Inspect `Permissions.cs:390, 440-443` and `QualityAndSafetyService.cs:338-367`.
- **Expected Behavior:** Only licensed Radiologists sign radiology reports, Pathologists verify lab reports, Infectious Disease specialists != requester approve ASP, PO approver != creator, and Receptionists see only administrative data.
- **Actual Behavior:** Unauthorized roles execute legally restricted medical sign-offs and self-approvals.
- **Evidence:** `Permissions.cs:390, 440-443`, `QualityAndSafetyService.cs:355`.
- **Business Impact:** Severe medical-legal liability, regulatory non-compliance, procurement fraud risk, and patient privacy breach.
- **Recommended Solution:** Strip `Radiology.Report/Addendum/AcknowledgeCritical`, `Laboratory.Verify`, and `Patients.ManageDocuments` from `LabTechnician`, remove `MedicalRecords.View` from `Receptionist`, split request/approve permissions, and enforce `approverId != requesterId` in services.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-013` — Hardcoded Seeded Admin/Patient Credentials & Unscrubbed Secret Commit in Git History
- **Issue ID:** `SEC-013`
- **Title:** Hardcoded Seeded Admin & Patient Credentials in Migrations/Code & Unscrubbed Historical DB Secrets in Git
- **Category:** Security (OWASP A07 / A02)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Runtime Verified
- **Affected Component:** `DefaultUsers.cs`, `UserConfiguration.cs`, `Migrations/`, Git History
- **Exact File Path:** `CurexMind.API/Abstractions/Consts/DefaultUsers.cs`, `EntitiesConfigurations/UserConfiguration.cs`, `Migrations/20251227204748_init.cs`, `Migrations/20260718171009_AddDefaultPatientUser.cs`
- **Line Number:** `DefaultUsers.cs:7-26`, `UserConfiguration.cs:37-68`, `20251227204748_init.cs:564-568`
- **Description:** Static Admin (`Admin@mohamed.com`) and Patient (`Patient@mohamed.com`) accounts with known PBKDF2 password hashes, plaintext password code comments (`[REDACTED]`), and static `SecurityStamp`s are embedded in migrations, while commit `71f9783` removed DB credentials without scrubbing earlier Git commits.
- **Technical Explanation:** Every migrated database automatically receives an active super-admin account with a publicly readable password (`confirmed live: POST /api/Auth/sign-in succeeded`). Meanwhile, `git show 71f9783 --stat` shows credentials were deleted from `appsettings*.json` in a normal commit, leaving them intact in parent Git objects.
- **Steps to Reproduce:** Inspect `DefaultUsers.cs:13, 25` and `git show 71f9783 --stat`.
- **Expected Behavior:** Zero hardcoded credentials or password comments in source/migrations; clean Git history (`SECURITY_RULES.md` §5.4).
- **Actual Behavior:** Known default admin login works on any deployed instance unless manually rotated, and historical DB secrets persist in `.git`.
- **Evidence:** `DefaultUsers.cs:10-26`, `evidence/test-outputs/live-api-authenticated-probes.txt`.
- **Business Impact:** Trivial administrative compromise of freshly deployed environments and exposure of historical database credentials.
- **Recommended Solution:** Remove `HasData` user seeding in favor of first-boot environment secret bootstrap with forced password change, rotate any previously committed DB passwords, and purge `.git` history with `git filter-repo`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-014` — Session Lifecycle Flaws (Broken Expired-JWT Logout, Plaintext RefreshTokens, User Enumeration, Survival on Disable)
- **Issue ID:** `SEC-014`
- **Title:** Authentication & Session Lifecycle Weaknesses (Expired-JWT Logout Failure, Plaintext RefreshTokens, 65-Minute Zombie Sessions, Enumeration & Cookie Side-Effect)
- **Category:** Security (OWASP A07)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `AuthService`, `JwtProvider`, `AccountService`, `StaffService`, `DI.cs`
- **Exact File Path:** `CurexMind.API/Services/AuthService.cs`, `Services/Interface/JwtProvider.cs`, `Services/AccountService.cs`, `Extentions/DI.cs`
- **Line Number:** `AuthService.cs:32-105, 232-236`, `JwtProvider.cs:89`, `AccountService.cs:16-29`, `DI.cs:88, 135-144`
- **Description:** Multiple session-management defects weaken authentication: logout fails once the JWT expires, refresh tokens are stored in plaintext, sessions survive password changes and staff disablement for 65 minutes, `SignInAsync` leaks account existence (`401` vs `400`) while issuing an Identity cookie, and `SignUp` lacks password policy/confirmation validation.
- **Technical Explanation:** `RevokeAsync` (`AuthService.cs:101-105`) calls `ValidateToken` with `ValidateLifetime = true`, rejecting logout once the 60-minute JWT expires and leaving the 30-day plaintext `RefreshToken` active. `ChangePasswordAsync`, `StaffService.ToggleStatusAsync`, `PatientService.Delete`, and `DoctorService.DeleteAsync` never revoke `RefreshTokens`, and `DI.cs:135` leaves default 5-minute `ClockSkew`. `SignInAsync:89-97` returns `401` for unknown email vs `400` for wrong password and calls `PasswordSignInAsync` (setting an `Identity.Application` cookie alongside `AllowCredentials()`). `DI.cs:88` uses weak 6-char default Identity password rules.
- **Steps to Reproduce:** Wait for JWT expiry and call `POST /api/Auth/revoke-refresh-token` (`401`); or call `POST /api/Auth/sign-in` with unknown email (`401`) vs valid email + wrong password (`400`).
- **Expected Behavior:** Logout validates signature with `ValidateLifetime = false` (or revokes by `RefreshToken` hash directly), stores SHA-256 hashed refresh tokens, revokes all tokens on password change/disablement, sets `ClockSkew = TimeSpan.Zero`, uses `CheckPasswordSignInAsync` with uniform `401`, and enforces strong `IdentityOptions.Password`.
- **Actual Behavior:** Unrevoked 30-day plaintext tokens, 65-minute active JWTs for terminated staff, user enumeration, and unintended session cookies.
- **Evidence:** `AuthService.cs:89-105, 232-236`, `JwtProvider.cs:89`, `AccountService.cs:16-29`.
- **Business Impact:** Terminated staff or compromised accounts retain prolonged access to PHI; stolen DB snapshots expose plaintext 30-day session tokens.
- **Recommended Solution:** Hash refresh tokens (`SHA256`), fix `RevokeAsync` (`ValidateLifetime = false`), revoke tokens + check `SecurityStamp`/`IsDisabled` on sensitive actions, replace `PasswordSignInAsync` with `CheckPasswordSignInAsync`, unify `401` responses, and configure `IdentityOptions.Password` + `SignUpRequestValidator`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-015` — Stored XSS in 7 Printable Clinical HTML Generators & Frontend `Swal.fire({ html })` Sink
- **Issue ID:** `SEC-015`
- **Title:** Unencoded String Interpolation Enables Stored XSS in 7 Backend Printable HTML Reports & Frontend `Swal.fire({ html })`
- **Category:** Security (OWASP A03 — Cross-Site Scripting)
- **Severity:** HIGH
- **Confidence Level:** Potential Vulnerability — Code Verified
- **Affected Component:** Clinical HTML Report Generators & `stays/add/page.tsx`
- **Exact File Path:** `CurexMind.API/Services/{BillingAndRcm,EmergencyDepartment,EmrCdss,Laboratory,MedicalRecords,Pharmacy,Radiology}Service.cs`, `CurexMind.Web/src/app/(management)/stays/add/page.tsx`
- **Line Number:** `BillingAndRcmService.cs:633-713`, `EmergencyDepartmentService.cs:532-594`, `EmrCdssService.cs:619-688`, `LaboratoryService.cs:521-572`, `MedicalRecordsService.cs:558-603`, `PharmacyService.cs:517-539`, `RadiologyService.cs:438-497`, `stays/add/page.tsx:207`
- **Description:** Seven backend services build full `<!DOCTYPE html>` clinical/tax reports using raw C# `$"{...}"` string interpolation without `WebUtility.HtmlEncode(...)`, and `stays/add/page.tsx` passes raw API error text into `Swal.fire({ html: errorMsg })`.
- **Technical Explanation:** User-supplied fields (`Patient.FullName`, `ChiefComplaint`, `Allergen`, `Findings`, `ReceiptNotes`) are injected raw into HTML strings intended to be rendered/printed in a browser window (`PrintableHtml*` DTO properties), allowing `<script>`/`<img onerror=...>` execution in a clinician's browser context (`SECURITY_RULES.md` §5.2).
- **Steps to Reproduce:** Register a patient or clinical note containing `<img src=x onerror=alert(1)>` and render the returned `PrintableHtml` report in a browser or trigger an error in `stays/add/page.tsx`.
- **Expected Behavior:** All dynamic values interpolated into HTML are encoded via `System.Net.WebUtility.HtmlEncode` (and sanitized on the frontend via `DOMPurify` or `Swal.fire({ text })`).
- **Actual Behavior:** Raw HTML/JavaScript tags are emitted unescaped.
- **Evidence:** `PharmacyService.cs:517-539`, `LaboratoryService.cs:521-572`, `stays/add/page.tsx:207`.
- **Business Impact:** Stored XSS can steal clinician `localStorage` JWT/refresh tokens (`SEC-017`) and compromise staff accounts.
- **Recommended Solution:** Wrap every interpolated variable in `WebUtility.HtmlEncode(...)` across all 7 services and replace `html: errorMsg` with `text: errorMsg` in `stays/add/page.tsx`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-016` — Doctor-to-Doctor Impersonation Across Encounters, Prescriptions, Schedules, CDSS & Surgeries
- **Issue ID:** `SEC-016`
- **Title:** Missing Physician Ownership Verification Allows Doctor-to-Doctor Impersonation & Record Tampering
- **Category:** Security (OWASP A01 — Broken Object Level Authorization)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ClinicalEncountersController`, `DoctorScheduleController`, `EmrCdssController`, `SurgeryService`, `TelemedicineAndRpmService`
- **Exact File Path:** `CurexMind.API/Controllers/ClinicalEncountersController.cs`, `Controllers/DoctorScheduleController.cs`, `Errors/DoctorWorkflowErrors.cs`
- **Line Number:** `ClinicalEncountersController.cs:51, 80, 97, 157, 199`; `DoctorScheduleController.cs:56-122`; `DoctorWorkflowErrors.cs:49-50`
- **Description:** `DoctorWorkflowErrors.UnauthorizedDoctor` is dead code; endpoints trust `request.DoctorId` from JSON bodies instead of `User.GetDoctorId()`, allowing Doctor A (or a Pharmacist with `Prescriptions.Create`) to create, modify, sign off, or prescribe under Doctor B's identity.
- **Technical Explanation:** `CreateEncounter`, `CreatePrescription`, `CreateDiagnosticOrder`, and `AcknowledgeCdssAlert` read `DoctorId` from the request body without comparing it to the authenticated user's `Doctor` profile. `UpdateEncounter`, `SignOffEncounter`, `DoctorScheduleController` mutations, and `SurgeryService.CreateOperativeReportAsync` similarly omit lead-doctor ownership checks.
- **Steps to Reproduce:** Authenticate as Doctor A (or a `Pharmacist` for `CreatePrescription`) and submit `POST /api/clinical-encounters/{id}/prescriptions` specifying `DoctorId = DoctorB`.
- **Expected Behavior:** Services resolve `DoctorId` strictly from `User.GetUserId()` (unless `Admin`) and reject cross-doctor edits with `403 Forbidden`.
- **Actual Behavior:** Prescriptions, SOAP sign-offs, CDSS overrides, and operative reports are attributed to another physician.
- **Evidence:** `DoctorWorkflowErrors.cs:49` (0 references), `ClinicalEncountersController.cs:157`, `Permissions.cs:456`.
- **Business Impact:** Repudiation of legal medical signatures and unauthorized clinical attribution.
- **Recommended Solution:** Enforce `encounter.Doctor.UserId == currentUserId` across all encounter, prescription, schedule, CDSS, telemedicine, and operative report mutations, and remove `Prescriptions.Create` from `Pharmacist`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `BE-008` — Missing `app.UseStaticFiles()` Causes `404 Not Found` on All Uploaded Images & Documents
- **Issue ID:** `BE-008`
- **Title:** Missing `app.UseStaticFiles()` Middleware Causes 100% `404 Not Found` on Uploaded Doctor & Patient Avatars
- **Category:** Backend
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Runtime Verified
- **Affected Component:** `Program.cs` Middleware Pipeline & `PatientService`
- **Exact File Path:** `CurexMind.API/Program.cs`, `CurexMind.API/Services/PatientService.cs`
- **Line Number:** `Program.cs:86-110`, `PatientService.cs:146`
- **Description:** `Program.cs` never calls `app.UseStaticFiles()`, so every uploaded avatar URL (`/uploads/doctors/...`, `/uploads/patients/...`) returns `404 Not Found`; additionally, `PatientService.CreateAsync:146` returns `FileName` (client filename) instead of `StoredFileName`.
- **Technical Explanation:** ASP.NET Core does not serve files from `wwwroot` unless `UseStaticFiles()` is registered in the middleware pipeline.
- **Steps to Reproduce:** Start `CurexMind.API` and request `GET http://localhost:5252/uploads/doctors/282028ee-c2b1-45a0-9d25-8315195303d7.png` (an existing 150 KB file on disk).
- **Expected Behavior:** Sanitized public avatars are served with `X-Content-Type-Options: nosniff` (while private patient documents are moved outside `wwwroot` behind authenticated streaming endpoints per `SEC-009`).
- **Actual Behavior:** Live HTTP probe returned `404 Not Found` in `15 ms`.
- **Evidence:** `evidence/test-outputs/live-api-probes.txt`, `Program.cs:86-110`.
- **Business Impact:** All uploaded doctor and patient profile photos fail to load across client applications.
- **Recommended Solution:** First move `patient-documents` outside `wwwroot` (`SEC-009`), then configure `UseStaticFiles` scoped solely to sanitized public avatar directories with `nosniff` headers, and fix `PatientService.cs:146` to return `StoredFileName`.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-009` — Legacy `[Authorize(Roles = "Admin")]` vs `Permissions.cs` Locks Out `Receptionist`, `Accountant`, `Manager` & `Patient`
- **Issue ID:** `BE-009`
- **Title:** Conflicting `[Authorize(Roles = "Admin")]` Attributes & `HasAccessToPatient` Bugs Lock Legitimate Roles Out of Core APIs
- **Category:** Backend (Authorization Architecture)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `InvoiceController`, `AppointmentsController`, `StaysController`, `PaymentsController`, `DashboardController`, `PatientsController`, `UserExtention`
- **Exact File Path:** `CurexMind.API/Controllers/{Invoice,Appointments,Stays,Payments,Dashboard,Patients}Controller.cs`, `Extentions/UserExtention.cs`
- **Line Number:** `InvoiceController.cs:13`, `DashboardController.cs:13, 23`, `PatientsController.cs:78, 105, 129`, `UserExtention.cs:41-45`
- **Description:** Five legacy controllers hardcode `[Authorize(Roles = "Admin")]` or `"Admin,Patient"`, overriding `Permissions.cs` and returning `403 Forbidden` to `Receptionist`, `Accountant`, `Manager`, and `Doctor` — including `/api/Dashboard/receptionist-summary/{userId}`! Meanwhile, `PatientsController` locks `Patient` out of viewing their own appointments/stays and lets `Doctor` edit patient demographics without `Patients.Update`.
- **Technical Explanation:** Class-level `[Authorize(Roles = "Admin,Patient")]` on `InvoiceController` AND-combines with action attributes, blocking `Accountant`/`Receptionist`/`Manager`. `DashboardController` requires `Roles = "Admin"` on an endpoint named `receptionist-summary` (and ignores `userId` in `DashboardService.cs:20`). `PatientsController.cs:105, 129` requires `Permissions.Patients.View` (withheld from `Patient`), and `UserExtention.HasAccessToPatient` returns `false` for `Manager`, `Nurse`, `Pharmacist`, `LabTechnician`, and `Accountant`.
- **Steps to Reproduce:** Authenticate as a `Receptionist` and request `GET /api/Dashboard/receptionist-summary/{id}` or `GET /api/invoices` (`403 Forbidden`).
- **Expected Behavior:** All 32 controllers uniformly use `[HasPermission(Permissions.*)]` aligned with `Permissions.cs` and an accurate `HasAccessToPatient` helper.
- **Actual Behavior:** Core front-desk, accounting, management, and patient-self-view endpoints fail with `403 Forbidden`.
- **Evidence:** `DashboardController.cs:13, 23`, `InvoiceController.cs:13`, `PatientsController.cs:78, 105, 129`, `UserExtention.cs:41-45`.
- **Business Impact:** Non-Admin hospital staff cannot perform daily receptionist, billing, or management duties.
- **Recommended Solution:** Replace hardcoded `[Authorize(Roles = ...)]` on all 5 legacy controllers with `[HasPermission(Permissions.*)]`, add `[HasPermission(Permissions.Patients.Update)]` to `PatientsController.UpdatePatientAsync`, and update `HasAccessToPatient` for authorized staff/patient roles.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `BE-010` — Split Financial Payment Flows, Unvalidated Invoice Math, Cross-Patient Claim Hijacking & Fake `PaymentId`
- **Issue ID:** `BE-010`
- **Title:** Three Disconnected Payment Subsystems, Unvalidated Invoice Arithmetic, Cross-Patient Claim Hijacking & Ephemeral `PaymentId`
- **Category:** Backend (Financial Integrity)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `InvoiceService`, `BillingAndRcmService`, `ReceptionistWorkflowService`, `PaymentService`
- **Exact File Path:** `CurexMind.API/Services/InvoiceService.cs`, `Services/BillingAndRcmService.cs`, `Services/ReceptionistWorkflowService.cs`
- **Line Number:** `InvoiceService.cs:56-144`, `BillingAndRcmService.cs:305-312, 425-435, 488-554`, `ReceptionistWorkflowService.cs:474-553, 648-661`
- **Description:** CurexMind contains three unintegrated payment implementations that fail to reconcile ledgers, allow broken invoice math (`Total=1000, Final=0`, negative discounts/payments, deleting `Paid` invoices), allow claims on another patient's insurance policy, and return fabricated `Guid.NewGuid()` payment IDs.
- **Technical Explanation:**
  1. `ReceptionistWorkflowService.CollectFrontDeskFeeAsync:541` increments `invoice.PaidAmountEGP` and returns `PaymentId: Guid.NewGuid()` **without saving any `Payment` or `PatientReceipt` row** (`GetCurrentShiftAsync:650` also omits `Status == Open`).
  2. `BillingAndRcmService.CollectInvoicePaymentAsync:488` creates a `PatientReceipt` without updating `CashDrawerShift`; `GenerateClaimAsync:305` never checks `policy.PatientId == request.PatientId` or policy expiry; `AdjudicateClaimAsync:425` lacks a validator, allowing `ApprovedAmountEGP > TotalClaimAmountEGP` (negative patient copay).
  3. `InvoiceService.cs:56-144` never checks `FinalAmountEGP == TotalAmountEGP - DiscountEGP` and allows deleting `Paid` invoices (`:130`).
- **Steps to Reproduce:** Call `POST /api/receptionist/payments/collect` and query `Payments`/`PatientReceipts` for the returned `PaymentId` (`Not Found`); or create an invoice with `Total=1000, Discount=-500, Final=0`.
- **Expected Behavior:** Unified transactional financial ledger enforcing exact arithmetic invariants, policy ownership/validity checks, persisted receipts, and immutable paid invoices (credit-note reversals only).
- **Actual Behavior:** Unreconciled cash drawers, phantom payment IDs, insurance policy hijacking, and corruptible invoice balances.
- **Evidence:** `ReceptionistWorkflowService.cs:541, 650`, `BillingAndRcmService.cs:305, 425`, `InvoiceService.cs:56-61, 130`.
- **Business Impact:** Severe accounting discrepancies, failed financial audits, and insurance claim fraud/rejections.
- **Recommended Solution:** Consolidate payment collection into a single transactional `IBillingLedgerService`, enforce server-side invoice/claim math and policy ownership, and block deletion of paid invoices.
- **Estimated Complexity:** High (3–5 days)

---

## `BE-011` — Direct `ApplicationUser.Email` Mutation Leaves `NormalizedEmail` Stale & Breaks Login
- **Issue ID:** `BE-011`
- **Title:** Updating Patient or Doctor Email Directly via `DbContext` Leaves `NormalizedEmail` Stale & Locks Users Out of Login
- **Category:** Backend
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `PatientService`, `DoctorService`
- **Exact File Path:** `CurexMind.API/Services/PatientService.cs`, `CurexMind.API/Services/DoctorService.cs`
- **Line Number:** `PatientService.cs:76, 219`, `DoctorService.cs:281`
- **Description:** Updating a patient's or doctor's email mutates `user.Email` directly without updating `user.NormalizedEmail`, preventing the user from signing in with their updated email; additionally, receptionist-created patients (`PatientService.cs:76`) have `PasswordHash == null` with no invite/reset flow.
- **Technical Explanation:** `AuthService.SignInAsync` calls `_userManager.FindByEmailAsync(email)`, which queries `WHERE NormalizedEmail = @norm`. Direct assignment `p.User.Email = request.Email.Trim()` leaves `NormalizedEmail` holding the old uppercase address.
- **Steps to Reproduce:** Update a patient's email via `PUT /api/Patients/{id}` and attempt `POST /api/Auth/sign-in` with the new email (`401 Unauthorized`).
- **Expected Behavior:** Email updates use `_userManager.SetEmailAsync(user, newEmail)` (updating `NormalizedEmail` and security stamp), and staff-registered patients receive a password-setup token.
- **Actual Behavior:** Updated users are locked out of login under their new email and duplicate-email checks break.
- **Evidence:** `PatientService.cs:76, 219`, `DoctorService.cs:281`.
- **Business Impact:** Account lockouts and duplicate email collisions across patient and doctor profiles.
- **Recommended Solution:** Replace direct `user.Email = ...` assignments with `await _userManager.SetEmailAsync(...)` and implement an email/SMS password-invite flow for staff-created patients.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-012` — QuestPDF Omits `.ThenInclude(User/Clinic)`, Prints Cancelled Rx as Active, & Fails on Linux Fonts
- **Issue ID:** `BE-012`
- **Title:** Medical PDF Reports Print Blank/MRN Patient Names (Missing `.ThenInclude`), Mark Cancelled Prescriptions `"Active"`, & Use Unavailable `Arial` Font on Linux
- **Category:** Backend
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `MedicalPdfReportGenerator`, `CurexMind.API/Dockerfile`
- **Exact File Path:** `CurexMind.API/Services/MedicalPdfReportGenerator.cs`, `CurexMind.API/Dockerfile`
- **Line Number:** `MedicalPdfReportGenerator.cs:28-69, 106, 193-229`, `Dockerfile:19-26`
- **Description:** Generated prescription and encounter PDFs omit `.ThenInclude(p => p.User)` and `.ThenInclude(d => d.Clinic)` (printing fallback MRNs/hardcoded clinic names instead of real names), hardcode `"Status: Active Prescribed"` even on cancelled prescriptions, and specify `Fonts.Arial` without installing fonts in the Linux Docker image.
- **Technical Explanation:** `GeneratePrescriptionPdfAsync` (`lines 28-33`) includes `Patient` and `Doctor` without their `ApplicationUser` or `Clinic` navigations, so `prescription.Patient?.User?.FullName` is always `null`. Line `106` hardcodes `"Status: Active Prescribed"` ignoring `prescription.IsCancelled`. Lines `68` and `228` specify `.FontFamily(Fonts.Arial)`, which fails font resolution or Arabic glyph shaping on bare `mcr.microsoft.com/dotnet/aspnet:9.0`.
- **Steps to Reproduce:** Cancel a prescription and call `GET /api/prescriptions/{id}/pdf`, or run PDF generation inside the Linux API container.
- **Expected Behavior:** PDFs include full patient/doctor/clinic names, display conspicuous `"CANCELLED — DO NOT DISPENSE"` watermarks when cancelled, and bundle an embedded Arabic-capable TTF font (e.g., `Cairo`/`Noto Sans Arabic`).
- **Actual Behavior:** Missing names on printed medical reports, active-looking cancelled prescriptions, and Linux container crashes.
- **Evidence:** `MedicalPdfReportGenerator.cs:28-55, 68, 106, 193-228`.
- **Business Impact:** External pharmacies may dispense cancelled printed prescriptions; clinical PDFs fail in containerized production.
- **Recommended Solution:** Add `.ThenInclude(p => p!.User)` and `.ThenInclude(d => d!.Clinic)`, render real `IsCancelled` status/watermark, and register bundled `.ttf` fonts via `QuestPDF.Drawing.FontManager.RegisterFont`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-004` — Widespread API Contract & Enum Drift (`ProfileImageUrl`, `/checkout` 404, `/management/*` 404, Timezone Off-by-One)
- **Issue ID:** `FE-004`
- **Title:** Severe Frontend–Backend Contract Drift Across Multipart Uploads, Routes, Enums & UTC Booking Dates
- **Category:** Frontend
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Management & Patient Portal Forms/Pages
- **Exact File Path:** `CurexMind.Web/src/app/(management)/patients/{add,edit/[id],[id]}/page.tsx`, `appointments/add/page.tsx`, `stays/add/page.tsx`, `src/app/(patient)/patient/{book,appointments,payment/[id]}/page.tsx`
- **Line Number:** `patients/add:113,125`; `patients/[id]:48,175,229`; `appointments/add:273`; `stays/add:427`; `patient/book:140-150`; `patient/payment/[id]:49-59,233-237`
- **Description:** Beyond the 5 crashing list screens (`FE-001`), 9 additional frontend workflows send wrong field names, hit non-existent URLs, map wrong enum integers, or shift appointment dates backward by 1 day in `UTC+2`/`UTC+3`.
- **Technical Explanation:**
  1. `patients/add` & `edit/[id]` append `'ProfileImageUrl'` instead of `'ProfileImage'` (dropping all photos) and generate Arabic usernames rejected by Identity.
  2. `patients/[id]` calls `GET /api/Invoices/patient/${id}` (404; real route is `/api/Patients/{id}/invoices`) and links to `/management/appointments/add` & `/management/invoices/add` (404).
  3. `patient/book` converts local midnight `setHours(0,0,0,0)` via `.toISOString()`, shifting `2026-11-20T00:00+02:00` to `2026-11-19T22:00:00Z` (**yesterday**), and sends `'In_Person'` instead of `'In_Clinic'`.
  4. Enum mismatches corrupt `appointments/add` (`Cancelled=2` saves as `Waiting=2`), `stays/add` (`Emergency=3` invalid), `patient/appointments` (integer status vs string `'Confirmed'`), and `patient/payment/[id]` (`Card=0` invalid, `Wallet=2` -> `CreditCard`, flat fields -> `Invalid Date` & hardcoded `200 جنيه`).
- **Steps to Reproduce:** Book an appointment from Cairo (`UTC+2`) on `/patient/book`, upload a patient photo on `/patients/add`, or click `"Add Appointment"` on `/patients/[id]`.
- **Expected Behavior:** Generated/shared OpenAPI TypeScript types guarantee 100% alignment of URLs, field names, enums, and `YYYY-MM-DD` date strings.
- **Actual Behavior:** Dropped photos, 404 navigation/API errors, wrong appointment/payment enum values, and off-by-one booking dates.
- **Evidence:** Cross-comparison of `CurexMind.Web/src/app/**` against `CurexMind.API/Controllers/*` & `Contracts/*`.
- **Business Impact:** Corrupted scheduling dates, lost patient photos, misrecorded payment methods/statuses, and broken links.
- **Recommended Solution:** Generate TypeScript types/enums directly from `/swagger/v1/swagger.json` (`openapi-typescript`), send date-only `"YYYY-MM-DD"` strings without UTC shifting, and fix multipart `'ProfileImage'` & route links.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-005` — Broken Role Routing (`Manager` -> `/unauthorized`, `Doctor`/`Receptionist` 403s, Staff -> `/patient`, Fake Staff Signup)
- **Issue ID:** `FE-005`
- **Title:** Broken Role Post-Login Routing, Staff Portal Lockouts, & Misleading `"Staff Signup"` Registration Flow
- **Category:** Frontend (Authentication & Role UX)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code & Browser Verified
- **Affected Component:** `login/page.tsx`, `register/page.tsx`, `(management)/layout.tsx`, `(patient)/layout.tsx`, `app/page.tsx`
- **Exact File Path:** `CurexMind.Web/src/app/(auth)/login/page.tsx`, `register/page.tsx`, `(management)/layout.tsx`, `(patient)/layout.tsx`, `app/page.tsx`
- **Line Number:** `login/page.tsx:60-73`, `(management)/layout.tsx:52`, `(patient)/layout.tsx:38`, `register/page.tsx:170`, `app/page.tsx:91`
- **Description:** Only `Admin` and `Patient` have working post-login journeys; `Manager` is immediately bounced to `/unauthorized`, `Doctor` and `Receptionist` hit 403 errors on `/dashboard`, `Nurse`/`Pharmacist`/`LabTechnician`/`Accountant` are routed into the `/patient` portal, and `"تسجيل الموظفين"` (`/register`) secretly creates `Patient` accounts.
- **Technical Explanation:** `login/page.tsx:67` redirects `Manager` to `/dashboard`, but `(management)/layout.tsx:52` sets `allowedRoles={['Admin', 'Receptionist', 'Doctor']}` (excluding `'Manager'`). `(patient)/layout.tsx:38` omits `allowedRoles` completely, accepting clinical staff dumped there by `else router.push('/patient')`. Meanwhile, `/register` claims `"تسجيل موظف استقبال جديد للنظام"` (`evidence/screenshots/step_21.png`), while `/api/Auth/sign-up` assigns `DefaultRoles.Patient`.
- **Steps to Reproduce:** Sign in with a `Manager`, `Receptionist`, `Doctor`, or `Nurse` JWT; or inspect `/register` vs `AuthService.SignUpAsync`.
- **Expected Behavior:** Each role routes to an authorized workspace aligned with backend RBAC, and public `/register` accurately describes Patient self-registration.
- **Actual Behavior:** Immediate `/unauthorized` redirects, 403 failures, staff landing in the patient portal, and mislabeled signup UI.
- **Evidence:** `login/page.tsx:60-73`, `(management)/layout.tsx:52`, `register/page.tsx:170`.
- **Business Impact:** Hospital staff outside the single super-admin account cannot use the web application.
- **Recommended Solution:** Align `ProtectedRoute` `allowedRoles` and backend permissions (`BE-009`), build role-appropriate landing routes, add `allowedRoles={['Patient']}` to `(patient)/layout.tsx`, and relabel `/register` strictly as Patient Registration.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-006` — ~70% of Backend Hospital Modules (22 of 32 Controllers + SignalR Live Queue) Lack Frontend UI
- **Issue ID:** `FE-006`
- **Title:** 22 of 32 Backend Hospital Controllers & SignalR Live Queue Have Zero Frontend Implementation
- **Category:** Frontend (Product Completeness)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Repository & Roadmap Verified
- **Affected Component:** `CurexMind.Web` Application Scope
- **Exact File Path:** `TASKS.md`, `DEVELOPMENT_PLAN.md`, `CurexMind.Web/src/app/`
- **Line Number:** `TASKS.md:21-103`
- **Description:** While `CurexMind.API` exposes 32 controllers (289 HTTP endpoints) plus `/hubs/live-queue`, `CurexMind.Web` implements UI for only 10 controllers; all 47 clinical/operational tasks in `TASKS.md` (`TASK-101` through `TASK-604`) remain `[ ]` unstarted.
- **Technical Explanation:** Zero pages, components, SignalR clients (`@microsoft/signalr` is not installed), or stores exist for Doctor Workbench, Clinical Encounters/SOAP/E-Prescriptions, Live Queue TV, Pharmacy, Laboratory, Radiology, Inpatient Bed Map & MAR, Emergency Triage, Operating Room/Surgery, Inventory/CSSD/Biomedical, Insurance Claims/RCM, EMPI, EMR/CDSS, Telemedicine/RPM, Clinical Trials, Quality/Safety, Staff HR, Clinics, Rooms, or Account Settings.
- **Steps to Reproduce:** Compare `CurexMind.API/Controllers/*` (32 files) with `CurexMind.Web/src/app/**` (19 pages) and `TASKS.md`.
- **Expected Behavior:** Core clinical workflows (at minimum Doctor Workbench, Pharmacy, Lab, Receptionist Queue, and Admin HR/Clinics/Rooms) are accessible via the web frontend.
- **Actual Behavior:** 70%+ of backend capabilities are dark/unreachable without Swagger/cURL.
- **Evidence:** `TASKS.md:21-103`, [PROJECT_OVERVIEW.md](../PROJECT_OVERVIEW.md).
- **Business Impact:** System cannot operate end-to-end as a clinical hospital management platform until Phase 1–6 frontend milestones are delivered (after stabilizing existing defects).
- **Recommended Solution:** Complete stabilization of Phases 1–2 security/data/crash blockers first, then execute `TASKS.md` Milestones 1–6 incrementally with contract-first TypeScript types and E2E tests.
- **Estimated Complexity:** Very High (Multi-sprint roadmap)

---

## `FE-007` — Missing Next.js Edge `middleware.ts`, Post-Render Protected Flash & `btoa()` Arabic Crash
- **Issue ID:** `FE-007`
- **Title:** Missing Edge `middleware.ts`, Post-Render Protected Component Mounting & `window.atob()` UTF-8 Crash in `ProtectedRoute`
- **Category:** Frontend (Architecture & Auth Guard)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ProtectedRoute.tsx` & Next.js Routing Layer
- **Exact File Path:** `CurexMind.Web/src/components/ProtectedRoute.tsx`
- **Line Number:** Lines `22–62`
- **Description:** Route protection relies solely on a client `useEffect` in `ProtectedRoute.tsx` (no `src/middleware.ts` exists), mounting protected child components and firing authenticated API requests before redirecting unauthenticated users, while `window.atob()` at line 36 throws `InvalidCharacterError` on UTF-8 Arabic JWT payloads.
- **Technical Explanation:** In `ProtectedRoute.tsx:54-62`, as soon as `isHydrated` is `true`, `<>{children}</>` renders synchronously during the first pass while `useEffect` schedules `router.replace('/login')` after paint. Furthermore, `ProtectedRoute.tsx:36` manually calls `JSON.parse(window.atob(base64))` instead of using `jwtDecode` (which handles base64url + UTF-8), throwing on non-ASCII `fullName` claims and kicking valid Arabic-named users to `/login`!
- **Steps to Reproduce:** Visit `/dashboard` unauthenticated and observe child render/API firing before redirect; or sign in with an Arabic `fullName` when `authStore.role` falls back to `ProtectedRoute` token decoding.
- **Expected Behavior:** Edge `src/middleware.ts` enforces session cookie presence prior to rendering, and `ProtectedRoute` blocks rendering `<>{children}</>` synchronously when `!isAuthenticated || !isAuthorized` while using `jwtDecode`.
- **Actual Behavior:** Unauthorized component mount/network flash and UTF-8 `atob` decoding crash.
- **Evidence:** `ProtectedRoute.tsx:36, 54-62`.
- **Business Impact:** Unnecessary 401 API chatter, UI flash of restricted layouts, and broken login for users with Arabic display names.
- **Recommended Solution:** Guard `if (!isAuthenticated || (allowedRoles && !hasRole)) return null;` synchronously before `return <>{children}</>;`, replace `window.atob` with `jwtDecode`, and introduce `src/middleware.ts` once auth cookies are adopted.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DB-005` — 35+ Unique Indexes Lack `WHERE [IsDeleted] = 0`, Permanently Blocking Reuse After Soft Delete
- **Issue ID:** `DB-005`
- **Title:** 35+ Unique SQL Indexes Omit `WHERE [IsDeleted] = 0`, Causing Permanent Key Collisions After Soft Delete
- **Category:** Database
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** EF Core Entity Configurations (`EntitiesConfigurations/*.cs`)
- **Exact File Path:** `CurexMind.API/EntitiesConfigurations/{Patient,Doctor,Clinic,Room,Inpatient,Prescription,Laboratory,Radiology,Billing,Inventory,ClinicalTrials,Surgery,...}Configurations.cs`
- **Line Number:** e.g., `PatientConfiguration.cs:51-63`, `DoctorConfiguration.cs:57-59`, `ClinicConfiguration.cs:55-57`, `RoomConfiguration.cs:32-34`, `InpatientConfigurations.cs:23`
- **Description:** Over 35 `.IsUnique()` indexes on soft-deletable (`Auditable`) tables lack `.HasFilter("[IsDeleted] = 0")`, including business codes (`Clinic.Name`, `{ClinicId, RoomNumber}`, `{RoomId, BedNumber}`, `LicenseNumber`, `ItemCode`, `AssetTag`) and 10 one-to-one clinical child tables (`EncounterSoapNote.EncounterId`, `OperativeReport.SurgeryBookingId`, etc.).
- **Technical Explanation:** Soft-deleting sets `IsDeleted = 1` while leaving the row in SQL Server. Without `WHERE [IsDeleted] = 0` on unique indexes, recreating a deleted room/bed/clinic/doctor license or replacing a soft-deleted 1-to-1 clinical report throws SQL Error `2601`/`2627` (`Cannot insert duplicate key row`).
- **Steps to Reproduce:** Soft-delete Room `"101"` via `DELETE /api/Rooms/{id}` and attempt to re-create Room `"101"` in the same clinic (`500 DbUpdateException`).
- **Expected Behavior:** All unique indexes on soft-deleted entities include `.HasFilter("[IsDeleted] = 0")`.
- **Actual Behavior:** Soft-deleted identifiers and 1-to-1 clinical sub-records are permanently poisoned.
- **Evidence:** [DATABASE_REPORT.md](../DATABASE_REPORT.md) §3.1 (full list of 35+ indexes).
- **Business Impact:** Hospital admins cannot recreate deleted rooms, beds, clinics, staff licenses, or clinical sub-documents without DBA intervention.
- **Recommended Solution:** Append `.HasFilter("[IsDeleted] = 0")` (combined with existing `IS NOT NULL` predicates) across all `Auditable` unique indexes and apply via an EF migration.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DB-006` — `Auditable.UpdatedBy` Missing `[NotMapped]` Creates Enforced FK + Shadow `Clinics.UpdatedById1` & `Appointments.userId`
- **Issue ID:** `DB-006`
- **Title:** Missing `[NotMapped]` on `Auditable.UpdatedBy` Creates Asymmetric FKs, Shadow Column `Clinics.UpdatedById1`, & Mismatched Query Filters
- **Category:** Database
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Runtime Log Verified
- **Affected Component:** `Auditable.cs`, `Clinic.cs`, `Appointment.cs`, `Patient.cs`, `ApplicationDbContext.cs`
- **Exact File Path:** `CurexMind.API/Settings/Auditable.cs`, `Entities/{Clinic,Appointment,Patient,Invoice}.cs`
- **Line Number:** `Auditable.cs:15-19`, `Appointment.cs:28-29`, `Patient.cs:32`, `Invoice.cs:12`
- **Description:** `Auditable.UpdatedBy` omits `[NotMapped]`, generating unintended `FK_<Table>_AspNetUsers_UpdatedById` constraints across 60+ tables and duplicate shadow column `Clinics.UpdatedById1`, alongside accidental shadow FKs (`Appointments.userId`, `Appointments.InvoiceId`, `Reviews.PatientId`) and 3 `EF Core Warning 10622` query-filter mismatches.
- **Technical Explanation:** `CreatedBy` and `DeletedBy` carry `[NotMapped]`, whereas `UpdatedBy` does not. On `Clinic` (which also has `StaffMembers`), EF Core emitted `Validation[10625]` and created shadow `Clinics.UpdatedById1`! Furthermore, whenever unauthenticated/background code (`_currentUserId == "system"`) updates an `Auditable` row, SQL Server rejects `"system"` on `FK_*_AspNetUsers_UpdatedById`. EF Core also emitted `Validation[10622]` because `Doctor` and `Appointment` have `!IsDeleted` query filters while required dependents `Operation`, `Payment`, and `Review` do not.
- **Steps to Reproduce:** Start `CurexMind.API` and inspect startup logs (`warn: Microsoft.EntityFrameworkCore.Model.Validation[10625]` and `[10622]`).
- **Expected Behavior:** Zero accidental shadow FKs and zero EF Core model validation warnings on startup.
- **Actual Behavior:** Four EF Core model validation warnings emitted on every startup, dead shadow columns in SQL, and FK crashes on `"system"` updates.
- **Evidence:** `evidence/logs/api-startup-ef-warnings.log`, `Auditable.cs:17`, `Appointment.cs:28-29`.
- **Business Impact:** Unexpected empty/null results when querying `Payments`/`Operations`/`Reviews` of soft-deleted records, plus FK crashes in background/test updates.
- **Recommended Solution:** Add `[NotMapped]` to `Auditable.UpdatedBy` (or configure explicit nullable `UserId` FKs consistently using `null` instead of `"system"`), remove dead navigations (`Appointment.user`, `Patient.Reviews`, `Invoice.PaymentId`), and add matching soft-delete filters to `Operation`, `Payment`, and `Review`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DB-007` — Soft-Delete & HIPAA Audit Gaps (`Payment`/`Operation` Hard-Deletable, Null `DeletedOn`, Swallowed Audit Logs, 40+ Plaintext PHI)
- **Issue ID:** `DB-007`
- **Title:** Incomplete Soft-Delete Enforcement, Non-Immutable/Swallowed Clinical Audit Logs, & 40+ Plaintext PHI Columns
- **Category:** Database (Compliance & Data Governance)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ApplicationDbContext`, `MedicalRecordsService`, `Payment`, `Operation`, `ApplicationRole`, PHI Entities
- **Exact File Path:** `CurexMind.API/Data/ApplicationDbContext.cs`, `Services/MedicalRecordsService.cs`, `Entities/{Payment,Operation,ApplicationRole,PatientRiskAlert}.cs`
- **Line Number:** `ApplicationDbContext.cs:25-115, 207-222`, `MedicalRecordsService.cs:424-447`, `PatientRiskAlert.cs:30-45`
- **Description:** Financial `Payment` and surgical `Operation` entities lack soft-delete/audit columns; `PopulateAuditFields()` neither blocks physical `EntityState.Deleted` nor populates `DeletedById`/`DeletedOn`; `MedicalRecordAuditLog` is mutable, swallows failures, and covers <5% of clinical endpoints; and 40+ sensitive PHI text columns are stored in plaintext.
- **Technical Explanation:** `PopulateAuditFields()` (`ApplicationDbContext.cs:207-222`) handles only `Added` and `Modified` (leaving `DeletedById`/`DeletedOn` null when `IsDeleted = true` is set, and allowing `_context.Remove(...)` to issue SQL `DELETE`). `ApplicationRole` has `IsDeleted` without a query filter. `MedicalRecordAuditLog` inherits `Auditable` (`IsDeleted`), omits `UserRole`/`UserName`, swallows SQL exceptions in `try/catch`, and is never called by Encounter, Lab, Radiology, Pharmacy, Surgery, Inpatient, or Emergency controllers. Only 5 columns use `EncryptedStringConverter`, leaving SOAP notes, psychiatric HPI, allergies, HIV/HAI notes, and portal messages in plaintext.
- **Steps to Reproduce:** Soft-delete any patient/stay and check `DeletedOn`/`DeletedById` (`NULL`); or read an encounter via `GET /api/clinical-encounters/{id}` and check `MedicalRecordAuditLogs` (`0` rows written).
- **Expected Behavior:** Strict compliance with `BACKEND_RULES.md` §4.4–§5 and `SECURITY_RULES.md` §2.2 & §4 (`Append-Only` audit table logging all PHI access, intercepted soft-deletes populating `DeletedById`/`DeletedOn`, encrypted clinical notes).
- **Actual Behavior:** Missing deletion attribution, silent audit loss, hard-deletable payment/operation rows, and plaintext clinical narratives.
- **Evidence:** `ApplicationDbContext.cs:207-222`, `MedicalRecordsService.cs:424-447`, [DATABASE_REPORT.md](../DATABASE_REPORT.md) §5–§6.
- **Business Impact:** Failure to meet HIPAA/GDPR medical audit-trail immutability and PHI-at-rest protection mandates.
- **Recommended Solution:** Intercept `EntityState.Deleted` in `SaveChangesAsync` (converting `Auditable` deletes into `IsDeleted = true` + `DeletedById`/`DeletedOn`, and throwing on `MedicalRecordAuditLog` `Modified`/`Deleted`), add an action/middleware PHI audit logger, inherit `Auditable` on `Payment`/`Operation`, and encrypt sensitive clinical note columns (or enable SQL TDE).
- **Estimated Complexity:** High (3–5 days)

---

## `QA-002` — Playwright E2E Suite Fails (`2/9` Failed in Chromium), Uses Invalid Mock Tokens & Lacks `webServer`
- **Issue ID:** `QA-002`
- **Title:** Playwright E2E Test Suite Fails Out-of-the-Box (`2/9` Failed in Chromium), Seeds Invalid Tokens, & Lacks `webServer` Config
- **Category:** QA & Automated Testing
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Runtime Executed
- **Affected Component:** `CurexMind.Web/e2e/*`, `playwright.config.ts`
- **Exact File Path:** `CurexMind.Web/e2e/management.spec.ts`, `e2e/patient.spec.ts`, `e2e/i18n.spec.ts`, `playwright.config.ts`
- **Line Number:** `management.spec.ts:26`, `patient.spec.ts:7, 16`, `i18n.spec.ts:12, 25`, `playwright.config.ts:1-29`
- **Description:** Executing the Playwright E2E suite fails (`Exit Code 1`, 2 failed / 7 passed in Chromium), contradicts `task-006` report claims, and tests zero end-to-end backend-integrated clinical journeys.
- **Technical Explanation:**
  1. `management.spec.ts:26` calls `expect(page.locator(...)).first().toBeVisible()`, throwing `TypeError: expect(...).first is not a function`.
  2. `patient.spec.ts:16` fails Playwright strict mode (`locator('text=الفلاتر')` resolves to 2 elements), and line 7 seeds `'mock.valid.token'` which fails `jwtDecode`.
  3. `i18n.spec.ts:12, 25` wraps assertions inside `if (await btn.isVisible())` (can pass with 0 assertions).
  4. `playwright.config.ts` lacks a `webServer` block, failing with `ERR_CONNECTION_REFUSED` unless servers are manually started.
- **Steps to Reproduce:** Start `CurexMind.Web` and run `npx playwright test --project=chromium`.
- **Expected Behavior:** Playwright starts/connects to real API + Web servers, authenticates via `/login`, and verifies complete patient/admin/clinical workflows (`QA_RULES.md` §4).
- **Actual Behavior:** 2 of 9 tests fail immediately; remaining tests check static headings with mocked localStorage.
- **Evidence:** `evidence/test-outputs/playwright-e2e.txt`, `evidence/screenshots/playwright-management-*.png`, `playwright-patient-*.png`.
- **Business Impact:** Regressions — including all 5 live `TypeError` page crashes (`FE-001`) — went completely undetected.
- **Recommended Solution:** Fix `expect(locator.first())` and exact locators, add `webServer` to `playwright.config.ts`, remove `if (isVisible)` guards, and add real authenticated API-backed E2E journeys in CI.
- **Estimated Complexity:** Low (< 2h for existing specs; Medium for full E2E journeys)

---

## `QA-003` — False-Positive `FieldLevelEncryptionTests` (Same Tracked Context) & Sequential `AppointmentConcurrencyTests`
- **Issue ID:** `QA-003`
- **Title:** False-Positive Security & Concurrency Tests Assert Against In-Memory Tracked Entities & Sequential Execution
- **Category:** QA & Automated Testing
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `FieldLevelEncryptionTests`, `AppointmentConcurrencyTests`, `SeedSecurityTests`
- **Exact File Path:** `CurexMind.Tests/Unit/Services/FieldLevelEncryptionTests.cs`, `Integration/AppointmentConcurrencyTests.cs`, `Security/SeedSecurityTests.cs`
- **Line Number:** `FieldLevelEncryptionTests.cs:58-83`, `AppointmentConcurrencyTests.cs:209-210`, `SeedSecurityTests.cs:18-45`
- **Description:** Key tests claiming to verify transparent EF encryption and concurrent double-booking prevention do not actually test either mechanism.
- **Technical Explanation:** `FieldLevelEncryptionTests.cs:58-83` saves a `Patient` to `InMemory` and queries the **same tracked `DbContext`** without `ChangeTracker.Clear()` or raw SQL column inspection — passing even if `EncryptedStringConverter` is deleted! `AppointmentConcurrencyTests.cs:209-210` runs `await service1.CreateAppointmentAsync(...)` followed sequentially by `await service2.CreateAppointmentAsync(...)` on `InMemory`, testing sequential duplicate rejection rather than parallel race conditions (and missing `BE-001`'s SQL Server crash!).
- **Steps to Reproduce:** Inspect `FieldLevelEncryptionTests.cs:65-80` and `AppointmentConcurrencyTests.cs:209-210`.
- **Expected Behavior:** Encryption tests verify raw SQL column bytes start with ciphertext (`!= plaintext`) via `SqlCommand`/`SqliteCommand`; concurrency tests launch parallel `Task.WhenAll` requests against a real relational DB.
- **Actual Behavior:** Tests pass unconditionally while encryption (`SEC-007`/`DB-002`) and SQL Server booking transactions (`BE-001`) are broken.
- **Evidence:** `FieldLevelEncryptionTests.cs:58-83`, `AppointmentConcurrencyTests.cs:209-210`.
- **Business Impact:** False assurance over critical HIPAA encryption and concurrency guarantees.
- **Recommended Solution:** Rewrite `FieldLevelEncryptionTests` to query raw SQLite/SQL Server table columns via ADO.NET, and rewrite `AppointmentConcurrencyTests` using `Task.WhenAll` against SQL Server.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `QA-004` — Failing `npx tsc --noEmit` (`TS2339`) and Failing `npm run lint` (`eslint` Not Installed)
- **Issue ID:** `QA-004`
- **Title:** Frontend Static Analysis Gates Broken — `tsc --noEmit` Fails (`TS2339`) and `npm run lint` Fails (`eslint` Missing)
- **Category:** QA & Automated Testing
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Runtime Executed
- **Affected Component:** `CurexMind.Web` Typecheck & Lint Tooling
- **Exact File Path:** `CurexMind.Web/package.json`, `CurexMind.Web/tsconfig.json`, `CurexMind.Web/e2e/management.spec.ts`
- **Line Number:** `package.json:9, 25-40`, `e2e/management.spec.ts:26`
- **Description:** Both TypeScript full-project checking (`npx tsc --noEmit`) and linting (`npm run lint`) fail with Exit Code `1`.
- **Technical Explanation:** `next build` skips `e2e/*.ts` during page compilation, leaving `e2e/management.spec.ts:26` (`TS2339`) broken in `tsc --noEmit`. Meanwhile, `package.json` defines `"lint": "next lint"` without `eslint` or `eslint-config-next` installed in `devDependencies` and without an `eslint.config.mjs` file, causing `npm run lint` to prompt interactively and exit `1` (violating `DEVELOPMENT_PLAN.md` §302).
- **Steps to Reproduce:** Run `npx tsc --noEmit` and `npm run lint` inside `CurexMind.Web`.
- **Expected Behavior:** Both commands exit `0` with strict TypeScript and Next.js/React/a11y ESLint rules enforced.
- **Actual Behavior:** Both commands fail with `Exit Code 1`.
- **Evidence:** `evidence/test-outputs/frontend-typecheck.txt`, `evidence/test-outputs/frontend-lint.txt`.
- **Business Impact:** Zero automated lint enforcement for React hooks, accessibility (`jsx-a11y`), or `no-explicit-any` rules.
- **Recommended Solution:** Fix `e2e/management.spec.ts:26`, install `eslint` + `@eslint/eslintrc` + `eslint-config-next` (migrating from deprecated `next lint` to ESLint CLI flat config), and enforce both in `.github/workflows/ci.yml`.
- **Estimated Complexity:** Low (< 2h)

---

## `UX-001` — 5 Management Add/Edit Forms Are 100% English LTR in Arabic Shell; 5 Patient Subpages Are Arabic-Only
- **Issue ID:** `UX-001`
- **Title:** Broken Bilingual UX — 10 of 19 Pages Hardcode Single-Language Strings & Ignore `useSettingsStore`
- **Category:** UI/UX
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** Management Forms & Patient Subpages
- **Exact File Path:** `CurexMind.Web/src/app/(management)/{patients/add,patients/edit/[id],appointments/add,stays/add,invoices/add}/page.tsx`, `src/app/(patient)/patient/{appointments,book,doctors/[id],payment/[id],rate/[id]}/page.tsx`
- **Line Number:** e.g., `invoices/add/page.tsx:208` (`dir="ltr"`), `stays/add/page.tsx:224` (`dir="ltr"`), `patient/book/page.tsx:221` (`dir="rtl"`)
- **Description:** Half of all pages in `CurexMind.Web` do not import `useSettingsStore`: all 5 Management Add/Edit forms render 100% English LTR inside the Arabic RTL shell, while all 5 Patient subpages render 100% Arabic RTL even when switched to English.
- **Technical Explanation:** `translations.ts` covers only top-level navigation, auth, landing, dashboard, and partial list headers; form/subpage components hardcode English or Arabic literals and static `dir="ltr"`/`dir="rtl"` attributes. Additionally, `/invoices/add` displays HVAC service types (`Installation`, `Maintenance`, `Emergency Repair`).
- **Steps to Reproduce:** Open `http://127.0.0.1:5500/patients/add` or `/invoices/add` in Arabic mode (`step_33.png`, `step_52.png`), or switch to English and open `/patient/appointments`.
- **Expected Behavior:** Every screen dynamically switches language and `dir` via `translations.ts` (`UI_UX_RULES.md` §3.1).
- **Actual Behavior:** Jarring hybrid Arabic/English split screens and non-functional language switching on 10 routes.
- **Evidence:** `evidence/screenshots/step_33.png`, `step_52.png`, [UI_UX_REPORT.md](../UI_UX_REPORT.md) §1.1.
- **Business Impact:** High cognitive friction for Arabic-speaking receptionists/nurses and English-speaking patients/expats.
- **Recommended Solution:** Externalize all strings across the 10 pages into `src/i18n/translations.ts`, remove hardcoded `dir="ltr"`/`dir="rtl"` wrappers, and replace HVAC seed `ServiceTypes` with medical billing categories.
- **Estimated Complexity:** High (3–5 days)

---

## `UX-002` — 80+ Physical Directional Tailwind Classes (`text-left`, `pl-9`, `border-r`) Break Arabic RTL Layouts
- **Issue ID:** `UX-002`
- **Title:** Pervasive Physical Directional CSS Utilities (`text-left`, `pl-*`, `ml-*`, `border-r`) Cause Visual RTL Breakage
- **Category:** UI/UX (RTL Engineering)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** Management Layouts, Tables & Search Inputs
- **Exact File Path:** `CurexMind.Web/src/app/(management)/{layout,patients/page,appointments/page,invoices/page,stays/page,patients/[id]/page}.tsx`
- **Line Number:** `(management)/layout.tsx:58,142,234`; `patients/page.tsx:123,163-168,219`; `appointments/page.tsx:92,131`; `invoices/page.tsx:48,87`; `stays/page.tsx:85,124`
- **Description:** Over 80 occurrences of forbidden physical directional classes (`UI_UX_RULES.md` §3.1) cause left-aligned Arabic tables, text overlapping search icons (`patients/page.tsx`), and missing inner sidebar borders in RTL.
- **Technical Explanation:** Tables hardcode `text-left` instead of `text-start`; `(management)/layout.tsx` uses `border-r` instead of `border-e` (placing the border on the right viewport edge in RTL); `patients/page.tsx:163` pairs `pl-9` with an RTL `right-0` search icon.
- **Steps to Reproduce:** View `/dashboard` (`step_29.png`) and `/patients` (`step_31.png`) in default Arabic RTL mode.
- **Expected Behavior:** 100% logical CSS properties (`ms-*`, `me-*`, `ps-*`, `pe-*`, `start-*`, `end-*`, `text-start`, `border-e`).
- **Actual Behavior:** Clipped search text, missing sidebar divider, and misaligned RTL table columns.
- **Evidence:** `evidence/screenshots/step_29.png`, `step_31.png`.
- **Business Impact:** Degrades visual polish and readability across Arabic clinical workflows.
- **Recommended Solution:** Codemod all physical directional Tailwind classes across `src/` to logical equivalents (`ps-`, `pe-`, `ms-`, `me-`, `start-`, `end-`, `text-start`, `text-end`, `border-s`, `border-e`).
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `UX-003` — Mobile (`375x812`) Horizontal Header Overflow (`x: -123px` Off-Screen Button) & Clipped Form Labels
- **Issue ID:** `UX-003`
- **Title:** Landing Page Mobile Header Overflows Off-Screen (`x: -123.2px`) & Form Labels Clip (`"Wa"` for `"Wallet"`)
- **Category:** UI/UX (Responsive Design)
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** Landing Page Header (`src/app/page.tsx`) & Management Forms (`invoices/add/page.tsx`, `patients/page.tsx`)
- **Exact File Path:** `CurexMind.Web/src/app/page.tsx`, `src/app/(management)/invoices/add/page.tsx`, `patients/page.tsx`
- **Line Number:** `src/app/page.tsx:60-98`, `invoices/add/page.tsx:480-510`, `patients/page.tsx:135-148`
- **Description:** On `375x812` mobile screens, the Landing header lacks a responsive menu and pushes `"تسجيل الموظفين"` off-screen to `x: -123.2px`; on `/invoices/add`, the `"Wallet"` radio option clips to `"Wa"`.
- **Technical Explanation:** `src/app/page.tsx` renders all desktop header controls inline without wrapping or collapsing into a mobile drawer; `invoices/add/page.tsx` uses rigid grid column widths without `min-w-0` / responsive column counts for payment method cards.
- **Steps to Reproduce:** Open `http://127.0.0.1:5500/` at `375x812` (`step_17.png`) and `http://127.0.0.1:5500/invoices/add` (`step_54.png`).
- **Expected Behavior:** Zero off-screen overflow or truncated interactive labels across `375px–1920px` viewports.
- **Actual Behavior:** Unreachable off-screen header CTA on mobile and unreadable `"Wa"` payment label.
- **Evidence:** `evidence/screenshots/step_17.png`, `step_54.png`.
- **Business Impact:** Mobile visitors on the public landing page experience a broken header, and billing staff see truncated payment selectors.
- **Recommended Solution:** Add a mobile hamburger menu (or compact responsive CTA bar) on `src/app/page.tsx` and use `grid-cols-2 sm:grid-cols-4` on payment method cards in `invoices/add/page.tsx`.
- **Estimated Complexity:** Low (< 2h)

---

## `A11Y-001` — ~70+ Form Inputs Across All 12 Forms Lack `<label htmlFor>` + `id` Programmatic Association
- **Issue ID:** `A11Y-001`
- **Title:** Systemic Failure of Programmatic Form Labeling Across All 12 Application Forms (WCAG 1.3.1, 4.1.2)
- **Category:** Accessibility
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Live Browser & Code Verified
- **Affected Component:** All Auth, Management, and Patient Forms
- **Exact File Path:** `CurexMind.Web/src/app/{(auth)/login,(auth)/register,(management)/patients/add,(management)/patients/edit/[id],(management)/appointments/add,(management)/invoices/add,(management)/stays/add,(patient)/patient/book,(patient)/patient/payment/[id],(patient)/patient/rate/[id]}/page.tsx`
- **Line Number:** e.g., `login/page.tsx:137-170`, `register/page.tsx:180-335`, `patients/add/page.tsx:201-436`
- **Description:** Roughly 70+ `<input>`, `<select>`, and `<textarea>` elements across all 12 forms render sibling `<label>` elements without `htmlFor` or `id` attributes (login inputs also lack `name` attributes for password managers).
- **Technical Explanation:** Without `<label htmlFor="field-id">` + `<input id="field-id">` (or wrapping `<label>`), assistive technologies compute an empty accessible name for every form control, and clicking labels does not focus inputs.
- **Steps to Reproduce:** Inspect any form input on `/login`, `/register`, `/patients/add`, or `/patient/book` in Chrome DevTools Accessibility tree.
- **Expected Behavior:** Every form control has a unique `id` bound via `<label htmlFor={id}>` and valid `name` / `autoComplete` attributes.
- **Actual Behavior:** Screen readers announce anonymous `"textbox"` / `"combobox"` controls across the entire app.
- **Evidence:** [ACCESSIBILITY_REPORT.md](../ACCESSIBILITY_REPORT.md) §2 (`A11Y-001`).
- **Business Impact:** Excludes visually impaired patients and staff and violates healthcare accessibility mandates (WCAG 2.1 AA / Section 508).
- **Recommended Solution:** Create a reusable `<FormField id label error>` component that automatically wires `htmlFor`, `id`, `aria-invalid`, and `aria-describedby` across all forms.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `A11Y-002` — 15+ Icon-Only Buttons (All 5 Rating Stars, Password Toggles, Bells, Mobile Nav) Lack `aria-label`
- **Issue ID:** `A11Y-002`
- **Title:** 15+ Icon-Only Interactive Buttons Lack Accessible Names (`aria-label`) — WCAG 4.1.2
- **Category:** Accessibility
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Live Browser & Code Verified
- **Affected Component:** Star Rating, Auth Password Toggles, Layouts & Form Headers
- **Exact File Path:** `CurexMind.Web/src/app/(patient)/patient/rate/[id]/page.tsx`, `(auth)/{login,register}/page.tsx`, `(management)/layout.tsx`, `(patient)/layout.tsx`
- **Line Number:** `rate/[id]/page.tsx:156-169`, `login/page.tsx:177-185`, `register/page.tsx:310-350`, `(management)/layout.tsx:144,213,228,265`
- **Description:** Over 15 icon-only `<button>` elements — including all 5 star rating buttons, password visibility toggles, notification bells, mobile menu open/close buttons, and back arrows — have zero text, `aria-label`, or `title`.
- **Technical Explanation:** Buttons containing only Lucide `<svg>` icons expose no accessible name to the browser accessibility tree (`aria-hidden="true"` is also missing on decorative SVGs).
- **Steps to Reproduce:** Navigate `/patient/rate/[id]` or `/login` with a screen reader or inspect button accessible names in DevTools.
- **Expected Behavior:** Every icon-only button specifies a localized `aria-label` (plus `aria-pressed` / `aria-expanded` where stateful).
- **Actual Behavior:** Screen readers announce `"button"` with zero context.
- **Evidence:** `rate/[id]/page.tsx:156-169`, `(management)/layout.tsx:265`.
- **Business Impact:** Key navigation, password entry, and doctor rating actions are unusable for screen reader and voice-control users.
- **Recommended Solution:** Add localized `aria-label`s (and `role="radiogroup"` / `role="radio"` on the 5 rating stars) across all icon-only buttons.
- **Estimated Complexity:** Low (< 2h)

---

## `PERF-002` — Severe N+1 Storms & Full-Table Loads in EMPI Duplicates ($O(N^2)$), Availability (`5D+C+1`) & Fast Search (`.Take(200)`)
- **Issue ID:** `PERF-002`
- **Title:** Severe N+1 Query Storms & Full-Table RAM Loads in EMPI Deduplication, Receptionist Dashboard, & Fast Search
- **Category:** Performance
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `EmpiAndPortalService`, `ReceptionistWorkflowService`, `PharmacyService`, `InventoryAndCssdService`
- **Exact File Path:** `CurexMind.API/Services/EmpiAndPortalService.cs`, `Services/ReceptionistWorkflowService.cs`
- **Line Number:** `EmpiAndPortalService.cs:28-108`, `ReceptionistWorkflowService.cs:46-91, 397-468`
- **Description:** Three high-traffic endpoints execute catastrophic query patterns: `GET /api/empi/duplicates` loads the entire `Patients` table into RAM for an $O(N^2)$ loop with inner-loop SQL queries and `SaveChangesAsync`; `AvailabilityDashboard` fires `5D + C + 1` queries; and `FastSearchPatients` truncates `.Take(200)` **before** applying the search filter while running `2N` queries inside a loop.
- **Technical Explanation:** `FastSearchPatientsAsync:49` loads only the first 200 arbitrary patients into memory before checking `ArabicSearchHelper`, making patient #201+ permanently invisible to front-desk search! `AvailabilityDashboard:397-468` fires 5 separate SQL queries per doctor (511 queries for 100 doctors).
- **Steps to Reproduce:** Register >200 patients and search for patient #250 via `GET /api/receptionist/patients/fast-search?query=...` (returns empty!), or inspect `EmpiAndPortalService.cs:30-95`.
- **Expected Behavior:** Push filtering/projections into single SQL set queries (using normalized indexed name/phone columns) and run EMPI batch matching asynchronously via background jobs.
- **Actual Behavior:** Broken search completeness beyond 200 patients and exponential database CPU/latency growth.
- **Evidence:** `ReceptionistWorkflowService.cs:49, 61-71, 397-468`, `EmpiAndPortalService.cs:28-108`.
- **Business Impact:** Front-desk staff fail to find existing patients (creating duplicate charts) and dashboard/EMPI calls saturate SQL Server.
- **Recommended Solution:** Store a normalized Arabic search column (`NormalizedFullName`) indexed in SQL so `FastSearchPatientsAsync` filters in SQL before `.Take(20)`, batch `AvailabilityDashboard` into grouped queries, and move EMPI $O(N^2)$ scanning out of HTTP `GET`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `PERF-003` — Unindexed `RefreshToken.Token` (`nvarchar(max)` Full Scan), `PhoneNumber`, `InvoiceNumber`, `Stay.Status` & `Bed.Status`
- **Issue ID:** `PERF-003`
- **Title:** Missing Database Indexes on `RefreshToken.Token` (`nvarchar(max)`), `PhoneNumber`, `InvoiceNumber`, `Stay.Status` & `Bed.Status`
- **Category:** Performance / Database
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code & Migration Verified
- **Affected Component:** `RefreshToken`, `ApplicationUser`, `Invoice`, `Stay`, `Bed`, `QueueToken`
- **Exact File Path:** `CurexMind.API/Entities/RefreshToken.cs`, `Migrations/20251227204748_init.cs`, `EntitiesConfigurations/{Invoice,Stay,Inpatient,QueueToken}Configuration.cs`
- **Line Number:** `RefreshToken.cs:6`, `20251227204748_init.cs:47, 235`, `InvoiceConfiguration.cs:13-15`, `StayConfiguration.cs:48-49`
- **Description:** High-frequency lookup columns — most notably `RefreshToken.Token` (`nvarchar(max)`) and `AspNetUsers.PhoneNumber` (`nvarchar(max)`) — cannot be indexed and trigger full table scans on every token refresh and phone lookup, while expired refresh tokens accumulate infinitely on `ApplicationUser`.
- **Technical Explanation:** `AuthService.GenerateRefreshTokenAsync:135` queries `_userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.Token == request.RefreshToken))` over an unindexed `nvarchar(max)` column, and `OwnsMany` joins all historical tokens on every user query. `InvoiceNumber` also lacks both an index and uniqueness constraint.
- **Steps to Reproduce:** Inspect `20251227204748_init.cs:235` (`Token = table.Column<string>(type: "nvarchar(max)")`) and `api-startup-ef-warnings.log` (`LEFT JOIN [RefreshToken]`).
- **Expected Behavior:** `RefreshToken.TokenHash` (`char(64)` unique index), `PhoneNumber` (`nvarchar(30)` indexed), `InvoiceNumber` (unique filtered index), and composite `(Status, StartDate)` indexes on `Stays`/`Beds`, with periodic cleanup of expired tokens.
- **Actual Behavior:** Progressive login/refresh degradation (`3,019 ms` cold login already observed) and full scans on phone/invoice/census queries.
- **Evidence:** `evidence/logs/api-startup-ef-warnings.log`, `20251227204748_init.cs:47, 235`.
- **Business Impact:** Authentication latency and database I/O degrade steadily as token and patient tables grow.
- **Recommended Solution:** Convert `RefreshToken` to a standalone entity with indexed `TokenHash char(64)` + background cleanup job, constrain `PhoneNumber` to `nvarchar(32)` with an index, and index `InvoiceNumber`, `Stay.Status`, `Bed.Status`, and `QueueToken.Barcode`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DEVOPS-002` — Missing `CurexMind.Web/.dockerignore` Overwrites Alpine `node_modules` & Root `.dockerignore` Leaks `.env*`/`*.pubxml`
- **Issue ID:** `DEVOPS-002`
- **Title:** Missing `CurexMind.Web/.dockerignore` Breaks Local Windows Docker Builds & Root `.dockerignore` Leaks `.env*`/`*.pubxml`
- **Category:** DevOps & Infrastructure
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Docker Build Contexts (`CurexMind.Web/Dockerfile`, `.dockerignore`)
- **Exact File Path:** `CurexMind.Web/Dockerfile`, `.dockerignore`
- **Line Number:** `CurexMind.Web/Dockerfile:11-12`, `.dockerignore:1-5`
- **Description:** `CurexMind.Web/` lacks a `.dockerignore` file even though `docker-compose.yml` and CI set `context: ./CurexMind.Web`, causing `COPY . .` to overwrite Alpine Linux `node_modules` with host Windows binaries; meanwhile root `.dockerignore` allows `.env*`, `*.pubxml`, and `wwwroot/uploads/**` into the API image build context.
- **Technical Explanation:** Docker reads `.dockerignore` solely from the active build `context` directory (`./CurexMind.Web`). On a developer machine where `npm install` was run, `COPY . .` copies Windows `@tailwindcss/oxide` and `lightningcss` binaries over `/app/node_modules`, failing `npm run build` in Alpine. In the root context, `.pubxml` credentials (`SEC-001`) and 40+ patient PDFs in `wwwroot/uploads/` are copied straight into `curexmind-api` image layers!
- **Steps to Reproduce:** Inspect `CurexMind.Web/` (no `.dockerignore`) and `CurexMind.API/Dockerfile:10` (`COPY ["CurexMind.API/", "CurexMind.API/"]`).
- **Expected Behavior:** Strict `.dockerignore` in both `/` and `CurexMind.Web/` excluding `node_modules`, `.next`, `.env*`, `*.pubxml`, `wwwroot/uploads`, `docs`, `image`, and `showcase-automation`.
- **Actual Behavior:** Broken local `CurexMind.Web` Docker builds and sensitive/PHI files baked into `curexmind-api` Docker layers!
- **Evidence:** `.dockerignore` (91 bytes), `CurexMind.Web/Dockerfile:11-12`, `CurexMind.API/Dockerfile:10`.
- **Business Impact:** Container images leak deployment secrets and test/patient PDFs in immutable layers, and local web image builds fail on Windows/macOS hosts.
- **Recommended Solution:** Create `CurexMind.Web/.dockerignore` (`node_modules`, `.next`, `.env*`, `test-results`, `playwright-report`) and harden root `.dockerignore` (`**/.env*`, `**/*.pubxml`, `**/wwwroot/uploads/**`, `showcase-automation`, `image`, `PROJECT_AUDIT`).
- **Estimated Complexity:** Low (< 2h)

---

## `DEVOPS-003` — API Container Runs as `root`, Redirects HTTP->HTTPS Without TLS Port, & Lacks Health Check Endpoints
- **Issue ID:** `DEVOPS-003`
- **Title:** Production API Container Runs as `root`, Enables `UseHttpsRedirection()` on HTTP-Only Container, & Exposes Zero Health Checks
- **Category:** DevOps & Infrastructure
- **Severity:** HIGH
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `CurexMind.API/Dockerfile`, `Program.cs`, `docker-compose.yml`
- **Exact File Path:** `CurexMind.API/Dockerfile`, `CurexMind.API/Program.cs`, `docker-compose.yml`
- **Line Number:** `Dockerfile:19-26`, `Program.cs:97-100`, `docker-compose.yml:20-53`
- **Description:** Despite `task-006-production-readiness-report.md` claiming non-root execution, `CurexMind.API/Dockerfile` runs `dotnet` as `root` (`UID 0`), enables `UseHttpsRedirection()` while listening only on `http://+:5252`, and defines zero `/health` endpoints or container `HEALTHCHECK` probes.
- **Technical Explanation:** `mcr.microsoft.com/dotnet/aspnet:9.0` includes a built-in `app` user (`$APP_UID`), but `Dockerfile` never issues `USER $APP_UID`. `Program.cs:97-100` calls `UseHttpsRedirection()` whenever `!IsDevelopment()` (`ASPNETCORE_ENVIRONMENT=Production` in Dockerfile), causing Kestrel warnings or broken redirects behind non-TLS proxies. No `AddHealthChecks()`/`MapHealthChecks("/health")` exists for orchestrators/load balancers.
- **Steps to Reproduce:** Inspect `CurexMind.API/Dockerfile:19-26` and `Program.cs:97-110`.
- **Expected Behavior:** Container runs as `USER $APP_UID`, delegates TLS redirect cleanly via reverse-proxy headers/config, and exposes `/health/live` + `/health/ready` (checking SQL Server connectivity).
- **Actual Behavior:** Root container execution (`SEC-009` file-upload RCE would run as `root`!) and blind container orchestration without readiness probes.
- **Evidence:** `CurexMind.API/Dockerfile:19-26` vs `docs/production/task-006-production-readiness-report.md:36`.
- **Business Impact:** Elevated blast radius on container compromise and zero automated zero-downtime health probing.
- **Recommended Solution:** Add `USER $APP_UID` to `CurexMind.API/Dockerfile`, add `builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>()` + `app.MapHealthChecks("/health")`, and add `HEALTHCHECK` blocks in Docker/Compose.
- **Estimated Complexity:** Low (< 2h)
