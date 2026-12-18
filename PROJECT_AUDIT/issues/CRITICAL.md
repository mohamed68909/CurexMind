# Critical Severity Issues (`27` Issues)

All 27 **CRITICAL** issues represent severe security vulnerabilities, active clinical safety hazards, major patient/financial data loss risks, or 100% deterministic failures of core business workflows.

> **Redaction Notice:** Sensitive credentials, hashes, and cryptographic keys are redacted as `[REDACTED]`.

---

## `SEC-001` — Plaintext Production WebDeploy Credentials & `AllowUntrustedCertificate` on Disk
- **Issue ID:** `SEC-001`
- **Title:** Plaintext Production WebDeploy Credentials & `AllowUntrustedCertificate=true` Stored on Disk
- **Category:** Security (OWASP A07 / A02)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `CurexMind.API` Deployment Profiles
- **Exact File Path:** `CurexMind.API/Properties/PublishProfiles/site71393-WebDeploy.pubxml`, `CurexMind.API/Properties/PublishProfiles/site80307-WebDeploy.pubxml`
- **Line Number:** Lines `10–20`
- **Description:** Both MSDeploy publish profiles store plaintext production usernames (`site71393`, `site80307`) and passwords (`<Password>[REDACTED]</Password>`, `<_SavePWD>true</_SavePWD>`) along with `<AllowUntrustedCertificate>true</AllowUntrustedCertificate>`.
- **Technical Explanation:** Storing WMSVC credentials in XML publish profiles exposes full remote deployment rights to `curexmind4.runasp.net` and `curexmind1.runasp.net` to any person, backup, or archive reading the workspace, while `AllowUntrustedCertificate=true` disables TLS server certificate validation during deployment (enabling MITM credential capture).
- **Steps to Reproduce:** Inspect `CurexMind.API/Properties/PublishProfiles/site71393-WebDeploy.pubxml` lines `17–20`.
- **Expected Behavior:** Publish profiles never persist passwords (`_SavePWD=false`), enforce valid TLS certificates, and inject credentials exclusively via CI/CD secrets.
- **Actual Behavior:** Plaintext hosting passwords and TLS bypass flags are stored directly in `.pubxml` files.
- **Evidence:** `site71393-WebDeploy.pubxml:17-20`, `site80307-WebDeploy.pubxml:17-20`.
- **Business Impact:** Full Remote Code Execution (RCE) and complete patient database compromise on hosted environments if workspace artifacts leak.
- **Recommended Solution:** Immediately rotate both hosting passwords on `runasp.net`, delete `<Password>` and `<_SavePWD>` from `.pubxml` files, set `<AllowUntrustedCertificate>false</AllowUntrustedCertificate>`, and move deployment to GitHub Actions encrypted secrets.
- **Estimated Complexity:** Low (< 2h)

---

## `SEC-002` — Unauthenticated SignalR Hub (`/hubs/live-queue`) Broadcasting PHI to `Clients.All`
- **Issue ID:** `SEC-002`
- **Title:** Unauthenticated SignalR Hub Broadcasting Live Patient PHI to `Clients.All`
- **Category:** Security (OWASP A01 / HIPAA Privacy)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Real-Time Waiting Room Queue Hub
- **Exact File Path:** `CurexMind.API/Hubs/QueueDisplayHub.cs`, `CurexMind.API/Program.cs`, `CurexMind.API/Services/QueueNotificationService.cs`
- **Line Number:** `QueueDisplayHub.cs:5-38`, `Program.cs:109`, `QueueNotificationService.cs:30-32`
- **Description:** `/hubs/live-queue` requires no authentication and broadcasts every patient call across the entire hospital (`PatientName`, `MedicalRecordNumber`, `ClinicName`, `DoctorName`, `RoomNumber`) to `Clients.All`.
- **Technical Explanation:** `QueueDisplayHub` omits `[Authorize]`, `app.MapHub<QueueDisplayHub>("/hubs/live-queue")` omits `.RequireAuthorization()`, and `QueueNotificationService.NotifyPatientCalledAsync` invokes `await _hubContext.Clients.All.PatientCalled(payload)` in addition to clinic/doctor groups (also allowing anonymous `JoinDoctorQueue` subscriptions exposing clinical `Notes`).
- **Steps to Reproduce:** Connect any unauthenticated SignalR client to `ws://localhost:5252/hubs/live-queue` and listen to `PatientCalled` events while any doctor calls a patient.
- **Expected Behavior:** Hub requires authentication (or scoped kiosk token), broadcasts strictly to authorized `Clinic_{id}` group (`BACKEND_RULES.md` §6.1), and displays anonymized `QueueNumber` + `RoomNumber` on public TVs.
- **Actual Behavior:** Every anonymous WebSocket receives full PHI for all clinics (including Oncology/Psychiatry).
- **Evidence:** `QueueNotificationService.cs:32` (`await _hubContext.Clients.All.PatientCalled(payload);`).
- **Business Impact:** Severe HIPAA/GDPR PHI breach exposing real-time hospital attendance and sensitive specialty visits to anyone on the network.
- **Recommended Solution:** Add `[Authorize]` to `QueueDisplayHub`, configure JWT WebSocket token extraction in `JwtBearerEvents.OnMessageReceived`, remove `Clients.All.PatientCalled`, and strip `PatientName`/`MRN`/`Notes` from public display DTOs.
- **Estimated Complexity:** Low (< 2h)

---

## `SEC-003` — Missing `[HasPermission]` Allows Any `Patient` to Forge Global Order Sets & Prescriptions
- **Issue ID:** `SEC-003`
- **Title:** Missing `[HasPermission]` on Clinical Order Sets & Medication Screening Enables Prescription Forgery
- **Category:** Security (OWASP A01 — Broken Function Level Authorization)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `DoctorWorkbenchController`, `ClinicalOrderSetService`, `EmrCdssController`
- **Exact File Path:** `CurexMind.API/Controllers/DoctorWorkbenchController.cs`, `CurexMind.API/Services/ClinicalOrderSetService.cs`, `CurexMind.API/Controllers/EmrCdssController.cs`
- **Line Number:** `DoctorWorkbenchController.cs:110-145`, `ClinicalOrderSetService.cs:114-165`, `EmrCdssController.cs:193-200`
- **Description:** Five clinical endpoints have `[Authorize]` without `[HasPermission]`, allowing any `Patient` user to create hospital-wide drug protocols, apply order sets to any encounter (generating official prescriptions under the doctor's ID), and probe any patient's allergies/medications.
- **Technical Explanation:** `CreateOrderSet` (`POST /api/doctor-workbench/order-sets`) and `ApplyOrderSetToEncounter` (`POST /api/doctor-workbench/encounters/{encounterId}/apply-order-set/{orderSetId}`) only check `[Authorize]`. `ApplyOrderSetToEncounterAsync` creates a `Prescription` signed under `encounter.DoctorId`, mutates `PrimaryDiagnosisCode` even on locked/signed-off encounters, and skips allergy screening. `POST /api/emr/patients/{patientId}/screen-medications` similarly leaks patient allergy/medication counts to any authenticated user.
- **Steps to Reproduce:** Authenticate as `Patient@mohamed.com`, `POST /api/doctor-workbench/order-sets` with controlled medications, then `POST /api/doctor-workbench/encounters/{id}/apply-order-set/{orderSetId}`.
- **Expected Behavior:** Only authorized `Doctor`/`Admin` roles with `Permissions.Prescriptions.Create` and encounter ownership may create or apply order sets on unlocked encounters.
- **Actual Behavior:** Any `Patient` can forge signed prescriptions and alter locked clinical encounters.
- **Evidence:** `DoctorWorkbenchController.cs:128-144`, `EmrCdssController.cs:193-196`.
- **Business Impact:** Prescription fraud (narcotics/controlled drugs), tampering with signed legal medical records, and cross-patient PHI disclosure.
- **Recommended Solution:** Add `[HasPermission(...)]` to all 5 endpoints, enforce `encounter.DoctorId == User.GetDoctorId()` and `!encounter.IsSignedOff`, and run allergy/DDI screening before creating order-set prescriptions.
- **Estimated Complexity:** Low (< 2h)

---

## `SEC-004` — Systematic Patient-to-Patient IDOR / BOLA Across 21 Clinical, Telemedicine & Portal Endpoints
- **Issue ID:** `SEC-004`
- **Title:** Systematic Patient-to-Patient IDOR / BOLA Across 21 Clinical, Telemedicine, RPM & Portal Endpoints
- **Category:** Security (OWASP API1:2023 — Broken Object Level Authorization)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ClinicalEncountersController`, `TelemedicineController`, `EmpiAndPortalController`
- **Exact File Path:** `CurexMind.API/Controllers/ClinicalEncountersController.cs`, `CurexMind.API/Controllers/TelemedicineController.cs`, `CurexMind.API/Controllers/EmpiAndPortalController.cs`
- **Line Number:** `ClinicalEncountersController.cs:63-255`, `TelemedicineController.cs:56-168`, `EmpiAndPortalController.cs:79-154`
- **Description:** None of the 18 clinical controllers verify resource ownership (`User.HasAccessToPatient`), allowing Patient A to read, download, hijack, or modify Patient B's medical records across 21 endpoints.
- **Technical Explanation:** `DefaultRoles.Patient` holds `Encounters.View`, `Prescriptions.View`, `DiagnosticOrders.View`, `Telemedicine.View/JoinRoom/ManageRpm`, and `Portal.View/ManageProxy/SendMessages`. Endpoints accept arbitrary `{id}` or `{patientId}` route/body GUIDs without comparing `patient.UserId == User.GetUserId()`. Worst of all, `POST /api/portal/proxy/grant` (`EmpiAndPortalController.cs:79-93`) allows Patient A to pass `PatientId = PatientB` and `ProxyUserId = PatientA.UserId`, granting themselves legal proxy access to Patient B's account!
- **Steps to Reproduce:** Log in as Patient A and call `GET /api/patients/{patientB_Id}/prescriptions`, `GET /api/clinical-encounters/{encounterB_Id}/pdf`, `GET /api/telemedicine/sessions/{sessionB_Id}`, or `POST /api/portal/proxy/grant` targeting Patient B.
- **Expected Behavior:** Every patient-accessible endpoint verifies `patient.UserId == currentUserId` (or verified active proxy relationship) and returns `403 Forbidden` otherwise (`SECURITY_RULES.md` §1.2).
- **Actual Behavior:** Returns `200 OK` with full PHI, PDF exports, live video `MeetingToken`s, hospital-wide RPM alerts, and unauthorized proxy grants.
- **Evidence:** `ClinicalEncountersController.cs:63,122,139,169,180,211,233,247`; `TelemedicineController.cs:56,66,110,120,134,150,160`; `EmpiAndPortalController.cs:79,95,105,119,136,146`.
- **Business Impact:** Complete collapse of patient confidentiality across the hospital; medical identity theft and live video consultation eavesdropping.
- **Recommended Solution:** Implement a centralized `IPatientAuthorizationService.CanAccessPatientAsync(ClaimsPrincipal, Guid patientId)` enforcing strict self/proxy/assigned-clinician checks on all 21 endpoints.
- **Estimated Complexity:** High (3–5 days)

---

## `SEC-005` — Telemedicine Role Escalation — `Patient` Can Start/Complete Consultations & Set Fee Billing
- **Issue ID:** `SEC-005`
- **Title:** Telemedicine Role Escalation — `Patient` Granted `JoinRoom` Permission Guarding Consultation Completion & Billing
- **Category:** Security (OWASP A01 — Privilege Escalation)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `Permissions.cs`, `TelemedicineController`, `TelemedicineAndRpmService`
- **Exact File Path:** `CurexMind.API/Abstractions/Consts/Permissions.cs`, `CurexMind.API/Controllers/TelemedicineController.cs`, `CurexMind.API/Services/TelemedicineAndRpmService.cs`
- **Line Number:** `Permissions.cs:484`, `TelemedicineController.cs:82-108`, `TelemedicineAndRpmService.cs:106-175`
- **Description:** `DefaultRoles.Patient` is granted `Permissions.Telemedicine.JoinRoom`, which guards `POST /api/telemedicine/sessions/{id}/start` and `POST /api/telemedicine/sessions/{id}/complete`.
- **Technical Explanation:** Both Doctor-only lifecycle actions use `[HasPermission(Permissions.Telemedicine.JoinRoom)]`, and `CompleteConsultationAsync` never verifies `session.Doctor.UserId == doctorUserId`, accepting `DoctorConsultationNotes`, `PrescriptionId`, and `ConsultationFeeEGP` from the caller.
- **Steps to Reproduce:** Authenticate as a `Patient` and call `POST /api/telemedicine/sessions/{id}/complete` with `ConsultationFeeEGP: 0` (or `100000` on another patient's session) and fabricated `DoctorConsultationNotes`.
- **Expected Behavior:** Only the assigned `Doctor` (`Permissions.Telemedicine.ConductConsultation`) can start or complete a consultation, and fees derive from server-side tariffs.
- **Actual Behavior:** Any `Patient` can forge doctor consultation notes and set arbitrary billing charges.
- **Evidence:** `Permissions.cs:484`, `TelemedicineController.cs:83, 96`.
- **Business Impact:** Medical record falsification and financial billing fraud.
- **Recommended Solution:** Introduce a separate `Permissions.Telemedicine.ManageConsultation` permission restricted to `Doctor`/`Admin` and verify `session.Doctor.UserId == User.GetUserId()`.
- **Estimated Complexity:** Low (< 2h)

---

## `SEC-006` — Vertical Privilege Escalation (`Manager` -> `Admin`) & `DbSeeder` Granting 50 Doctors `Admin`
- **Issue ID:** `SEC-006`
- **Title:** Vertical Privilege Escalation (`Manager` -> `Admin`) in `StaffService` & `DbSeeder` Granting 50 Seeded Doctors `Admin`
- **Category:** Security (OWASP A01)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `StaffService`, `StaffRequestValidators`, `DbSeeder`, `SeedController`
- **Exact File Path:** `CurexMind.API/Services/StaffService.cs`, `CurexMind.API/Validations/Staff/StaffRequestValidators.cs`, `CurexMind.API/Helpers/DbSeeder.cs`, `CurexMind.API/Controllers/SeedController.cs`
- **Line Number:** `StaffService.cs:138-327`, `StaffRequestValidators.cs:9-19, 53-63`, `DbSeeder.cs:177-180`, `SeedController.cs:36`
- **Description:** Any `Manager` can promote themselves or any user to `Admin` (or disable all `Admin` accounts) via `/api/staff`, and `DbSeeder.SeedMockDataAsync` assigns `DefaultRoles.Admin` to all 50 seeded Doctor accounts.
- **Technical Explanation:** `Manager` holds `Permissions.Staff.Manage`, `AllowedRoles` in `StaffRequestValidators` includes `"Admin"`, and `StaffService` lacks caller role hierarchy checks (`Permissions.Users.Manage` is unused dead code). In `DbSeeder.cs:180`, `RoleId = adminRole.Id` is assigned inside the 50-doctor loop with a shared hardcoded password (`[REDACTED]`), and `SeedController.cs:36` only blocks `IsProduction()` (leaving `Staging`/`QA` exposed).
- **Steps to Reproduce:** Authenticate as a `Manager` and `PUT /api/Staff/{ownUserId}` with `"role": "Admin"`; or inspect `DbSeeder.cs:180`.
- **Expected Behavior:** Only `Admin` can assign/modify `Admin` or `Manager` roles; seeded doctors receive `DefaultRoles.Doctor`; seeding is restricted to `IsDevelopment()`.
- **Actual Behavior:** Full super-admin takeover by `Manager` or any seeded mock doctor account.
- **Evidence:** `DbSeeder.cs:180` (`RoleId = adminRole.Id`), `StaffRequestValidators.cs:11`.
- **Business Impact:** Complete administrative compromise of hospital system and audit controls.
- **Recommended Solution:** Enforce strict role-hierarchy checks in `StaffService`, fix `DbSeeder.cs:180` to use `doctorRole.Id`, and gate `SeedController` on `if (!_environment.IsDevelopment())`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-007` — Broken PHI Encryption — Hardcoded Key Always Used, Unauthenticated AES-CBC & Silent Fallback
- **Issue ID:** `SEC-007`
- **Title:** Broken PHI Encryption Architecture — Hardcoded Source Key Always Used, Unauthenticated AES-CBC, & Swallowed Tampering
- **Category:** Security (OWASP A02 — Cryptographic Failures)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `EncryptedStringConverter`, `AesEncryptionService`, `PatientConfiguration`, `ClinicalEncounterConfiguration`
- **Exact File Path:** `CurexMind.API/Helpers/EncryptedStringConverter.cs`, `CurexMind.API/Helpers/AesEncryptionService.cs`, `CurexMind.API/EntitiesConfigurations/PatientConfiguration.cs`, `CurexMind.API/EntitiesConfigurations/ClinicalEncounterConfiguration.cs`
- **Line Number:** `EncryptedStringConverter.cs:7-15`, `AesEncryptionService.cs:13-93`, `PatientConfiguration.cs:13`, `ClinicalEncounterConfiguration.cs:11`
- **Description:** EF Core value converters instantiate `new EncryptedStringConverter()` with `null`, completely ignoring `Encryption:Key` configuration and encrypting 100% of PHI in all environments with a hardcoded source-code string using unauthenticated AES-CBC.
- **Technical Explanation:** `EncryptedStringConverter.DefaultEncryptionService = new AesEncryptionService()` passes `configuration = null`, forcing `AesEncryptionService` to hash the hardcoded constant (`[REDACTED]`) at line 13 via unsalted `SHA256`. Furthermore, `Aes.Create()` uses malleable AES-CBC without HMAC/GCM, `Encrypt()` skips values starting with `"ENC:"` (`:34`), and `Decrypt()` catches all `Exception`s and returns raw input (`:88-92`).
- **Steps to Reproduce:** Configure a custom `Encryption__Key` environment variable, inspect `PatientConfiguration.cs:13`, and observe that `DefaultEncryptionService` ignores the environment key completely.
- **Expected Behavior:** Encryption uses authenticated `AesGcm` with a mandatory 256-bit key injected via DI (`ValidateOnStart`), failing closed on missing keys or tampered ciphertexts (`SECURITY_RULES.md` §2.2).
- **Actual Behavior:** Hardcoded key in source code decrypts every database backup regardless of production configuration.
- **Evidence:** `EncryptedStringConverter.cs:7` (`new AesEncryptionService()`), `AesEncryptionService.cs:13, 34, 88-92`.
- **Business Impact:** Total loss of at-rest encryption confidentiality if source code is accessed; non-compliance with HIPAA/GDPR encryption standards.
- **Recommended Solution:** Remove `DefaultKey`, enforce startup key validation, migrate to `AesGcm` with key-version prefixes (`v1:nonce:tag:ciphertext`), and pass `IEncryptionService` into `ApplicationDbContext` constructor.
- **Estimated Complexity:** High (3–5 days)

---

## `SEC-008` — Payment Price Tampering (`1 EGP`), Free `Wallet` Bypass & Raw Credit Card Storage in `Notes`
- **Issue ID:** `SEC-008`
- **Title:** Client-Controlled Payment Amount (`1 EGP`), Free Instant `Wallet` Confirmation Bypass, & Plaintext Credit Card Storage
- **Category:** Security (OWASP A04 / PCI-DSS)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `PaymentService`, `PaymentsController`, Patient Payment Page
- **Exact File Path:** `CurexMind.API/Services/PaymentService.cs`, `CurexMind.Web/src/app/(patient)/patient/payment/[id]/page.tsx`
- **Line Number:** `PaymentService.cs:59-75`, `payment/[id]/page.tsx:88-95, 233-276, 315-317`
- **Description:** Patients can confirm any appointment for `1 EGP` or `0` real money using `PaymentMethod.Wallet`, resurrect cancelled appointments, and submit raw credit card numbers in plaintext into `Payment.Notes`.
- **Technical Explanation:** `PaymentService.CreateAsync` accepts `request.Amount` directly without checking `Doctor.Price` or `Invoice`, sets `PaymentStatus.Success` + `AppointmentStatus.Confirmed` immediately whenever `Method == PaymentMethod.Wallet` (with zero gateway or wallet balance check), and ignores `appointment.Status == Cancel`. On the frontend, `payment/[id]/page.tsx:264, 276` prompts for `"اسم صاحب ورقم البطاقة الائتمانية"` in an unmasked `<input type="text">` and sends it inside `{ notes: phoneOrId }` while claiming `"معلوماتك مشفرة بالكامل"`.
- **Steps to Reproduce:** Call `POST /api/Payments/{appointmentId}` with `{"amount": 1, "method": 6, "notes": "4111..."}`.
- **Expected Behavior:** Payable amount is calculated strictly server-side; appointments confirm only via verified gateway webhooks or staff POS collection; PANs never touch application servers or `Notes` (PCI-DSS).
- **Actual Behavior:** Free appointment confirmation, arbitrary fee tampering, and plaintext PAN storage in SQL Server.
- **Evidence:** `PaymentService.cs:63-75`, `payment/[id]/page.tsx:92, 264`.
- **Business Impact:** Direct revenue loss, double-booked doctors via resurrected cancelled slots, and severe PCI-DSS compliance liability.
- **Recommended Solution:** Remove raw card inputs immediately (use hosted tokenization elements), derive `Amount` from `Doctor.Price` / `Invoice`, require `Pending` verification for external payments, and reject `Cancel`/`Completed` appointments.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-009` — Polyglot `"BM"` File Upload Extension Bypass to `wwwroot` & Unencrypted PHI PDFs in `wwwroot`
- **Issue ID:** `SEC-009`
- **Title:** Unrestricted File Extension Upload (`"BM"` 2-Byte Bypass -> `.aspx`/`.html`/`.svg` in `wwwroot`) & Unencrypted PHI Documents in `wwwroot`
- **Category:** Security (OWASP A03 / A04 / A05)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ImageFileService`, `PatientMedicalProfileService`
- **Exact File Path:** `CurexMind.API/Services/ImageFileService.cs`, `CurexMind.API/Services/PatientMedicalProfileService.cs`, `CurexMind.API/Settings/FileSettings.cs`
- **Line Number:** `ImageFileService.cs:27-38`, `PatientMedicalProfileService.cs:667, 692, 732`
- **Description:** `ImageFileService` validates only 2 magic bytes (`"42-4D"` = `"BM"`) and preserves any client file extension inside `wwwroot/uploads/`, while `PatientMedicalProfileService` stores unencrypted patient medical PDFs directly inside `wwwroot/uploads/patient-documents/`.
- **Technical Explanation:** `ImageFileService` checks `bytes.Take(2)` against `AllowedSignatures` (which includes `"42-4D"`) without checking `Path.GetExtension(file.FileName)` (`ImageExtensionValidator` in `Validations/Common/` is dead unwired code!). Uploading `shell.aspx` or `xss.html`/`xss.svg` starting with `"BM"` writes `${Guid}.aspx` / `${Guid}.html` into `wwwroot/uploads/{patients|doctors}/` (RCE/Stored XSS on IIS `runasp.net`). Meanwhile, 40+ patient PDFs reside unencrypted in `wwwroot/uploads/patient-documents/`, and `DownloadDocument` echoes raw client `ContentType`.
- **Steps to Reproduce:** Inspect `ImageFileService.cs:27-38` and `CurexMind.API/wwwroot/uploads/patient-documents/`.
- **Expected Behavior:** Strict extension whitelist (`.jpg`, `.png`, `.webp`), image re-encoding, server-mapped MIME types, `X-Content-Type-Options: nosniff`, and encrypted storage **outside `wwwroot`**.
- **Actual Behavior:** Arbitrary extensions with `"BM"` prefix land in `wwwroot`, alongside plaintext medical PDFs.
- **Evidence:** `ImageFileService.cs:27-38`, `PatientMedicalProfileService.cs:667`.
- **Business Impact:** Potential Remote Code Execution on IIS, Stored XSS, and unauthorized exposure of confidential patient medical documents.
- **Recommended Solution:** Move all upload directories outside `wwwroot`, enforce strict extension + full magic-byte + image decode validation, map `Content-Type` from verified extensions, and stream files with `Content-Disposition: attachment`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `SEC-010` — Vulnerable Dependencies (`next@15.5.24` Critical RCE/Cache Poisoning + 11 npm + 1 NuGet CVEs)
- **Issue ID:** `SEC-010`
- **Title:** Known Critical & High CVEs in Installed Dependencies (`next@15.5.24` RCE/Cache Poisoning, `undici`, `postcss`, `sharp`, `follow-redirects`, `SQLitePCLRaw`)
- **Category:** Security (OWASP A06 — Vulnerable and Outdated Components)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Tool Executed (`npm audit` & `dotnet list package --vulnerable`)
- **Affected Component:** `CurexMind.Web`, `CurexMind.Tests`
- **Exact File Path:** `CurexMind.Web/package.json`, `CurexMind.Web/package-lock.json`, `CurexMind.Tests/CurexMind.Tests.csproj`
- **Line Number:** `package.json:14, 18, 36, 39`; `CurexMind.Tests.csproj:22`
- **Description:** Automated dependency audits identified **12 npm vulnerabilities (`1 Critical`, `10 High`, `1 Moderate`)** in `CurexMind.Web` and **1 High NuGet transitive vulnerability** in `CurexMind.Tests`.
- **Technical Explanation:** `next@15.5.24` is affected by `GHSA-2464-fhr4-w9xw` (Unauthenticated RCE in Image Optimization API), `GHSA-4jqv-mc3x-m676` & `GHSA-mcj8-r9mp-w47p` (SSG/ISR cache poisoning in self-hosted apps), and `GHSA-p3m5-59mp-jv5r` (Server Actions DoS). High CVEs also affect `follow-redirects` (credential header leak), `postcss` (XSS & `.map` arbitrary file read), `sharp` (`CVE-2026-96889`), `undici` (TLS validation bypass & DoS), `picomatch`, `source-map-js`, and `SQLitePCLRaw.lib.e_sqlite3@2.1.10` (`GHSA-2m69-gcr7-jv3q`).
- **Steps to Reproduce:** Run `npm audit` in `CurexMind.Web` and `dotnet list CurexMind.sln package --vulnerable --include-transitive`.
- **Expected Behavior:** Zero Critical or High known CVEs in production/test dependency trees.
- **Actual Behavior:** 1 Critical, 11 High, and 1 Moderate advisories reported (`Exit Code 1`).
- **Evidence:** `evidence/test-outputs/npm-audit.txt`, `evidence/test-outputs/dotnet-vulnerable-packages.txt`.
- **Business Impact:** Self-hosted Next.js cache poisoning, DoS, TLS bypass, and potential RCE if image optimization is enabled.
- **Recommended Solution:** Upgrade `next`, `axios`/`follow-redirects`, `postcss`, `sharp`, `vitest`, and `Microsoft.EntityFrameworkCore.Sqlite` / `SQLitePCLRaw.bundle_e_sqlite3` to patched versions and add `npm audit --audit-level=high` to CI.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-001` — `AppointmentService` `Serializable` Transactions Crash 100% on SQL Server (`EnableRetryOnFailure`)
- **Issue ID:** `BE-001`
- **Title:** `AppointmentService` User-Initiated `Serializable` Transactions Crash 100% on SQL Server Due to `SqlServerRetryingExecutionStrategy`
- **Category:** Backend
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `AppointmentService`, `DI.cs`
- **Exact File Path:** `CurexMind.API/Services/AppointmentService.cs`, `CurexMind.API/Extentions/DI.cs`
- **Line Number:** `AppointmentService.cs:40-43, 116-119, 388-391`, `DI.cs:80-83`
- **Description:** Creating, updating, or patient-booking an appointment throws an unhandled `InvalidOperationException` (HTTP 500) on SQL Server because `BeginTransactionAsync` is called directly while `EnableRetryOnFailure` is active.
- **Technical Explanation:** `DI.cs:80` configures `sqlOptions.EnableRetryOnFailure(maxRetryCount: 10, ...)`. EF Core's `SqlServerRetryingExecutionStrategy` throws whenever `BeginTransactionAsync` is invoked outside `_context.Database.CreateExecutionStrategy().ExecuteAsync(...)`. All three transactional methods in `AppointmentService` omit `CreateExecutionStrategy()`.
- **Steps to Reproduce:** Connect `CurexMind.API` to SQL Server and send a valid `POST /api/Appointments` or `POST /api/Appointments/patient/{patientId}/book`.
- **Expected Behavior:** Appointment booking executes atomically inside `strategy.ExecuteAsync` and returns `200`/`201`.
- **Actual Behavior:** Crashes with HTTP 500 (`SqlServerRetryingExecutionStrategy does not support user-initiated transactions`).
- **Evidence:** `AppointmentService.cs:42`, `DI.cs:80`.
- **Business Impact:** Complete failure of core outpatient appointment booking and rescheduling on real SQL Server deployments.
- **Recommended Solution:** Wrap `CreateAppointmentAsync`, `UpdateAppointmentAsync`, and `CreateAppointmentPatientAsync` in `_context.Database.CreateExecutionStrategy().ExecuteAsync(...)`.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-002` — `QuickRegisterWalkInPatientAsync` Crashes on SQL Server (`Invoice.ServiceTypeId = Guid.Empty` FK)
- **Issue ID:** `BE-002`
- **Title:** Walk-In Patient Registration Crashes on SQL Server with `FK_Invoices_ServiceTypes_ServiceTypeId` Violation
- **Category:** Backend
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `ReceptionistWorkflowService`
- **Exact File Path:** `CurexMind.API/Services/ReceptionistWorkflowService.cs`, `CurexMind.API/EntitiesConfigurations/InvoiceConfiguration.cs`
- **Line Number:** `ReceptionistWorkflowService.cs:250-265, 288`, `InvoiceConfiguration.cs:60-63`
- **Description:** Walk-in registration with a target clinic and doctor always fails on SQL Server because the generated `Invoice` leaves `ServiceTypeId = Guid.Empty`.
- **Technical Explanation:** `InvoiceConfiguration` enforces a required FK from `Invoices.ServiceTypeId` to `ServiceTypes.Id`. `QuickRegisterWalkInPatientAsync` (`lines 250-265`) never assigns `ServiceTypeId`, causing `SaveChangesAsync` to fail on SQL Server, roll back the entire walk-in transaction, and leak raw `ex.InnerException?.Message` (`line 288`).
- **Steps to Reproduce:** Call `POST /api/receptionist/patients/walk-in` with valid `TargetClinicId` and `TargetDoctorId` against SQL Server.
- **Expected Behavior:** Assigns the `"Consultation"` `ServiceTypeId` (or nullable FK) and completes walk-in check-in + billing.
- **Actual Behavior:** Transaction rolls back with FK constraint failure.
- **Evidence:** `ReceptionistWorkflowService.cs:250-265`.
- **Business Impact:** Front-desk walk-in patient intake workflow is completely non-functional in production.
- **Recommended Solution:** Query/seed the default Consultation `ServiceType` (or accept `ServiceTypeId` in the DTO) before creating the walk-in `Invoice`, and sanitize error messages.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-003` — Pharmacy Narcotics Double-Dispensing, Self-Witnessing on Schedule II & Skipped Allergy Screening
- **Issue ID:** `BE-003`
- **Title:** Pharmacy Dispensing Allows Infinite Narcotics Re-Dispensing, Schedule II Self-Witnessing, & Unchecked Allergies
- **Category:** Backend (Clinical Safety & Regulatory Compliance)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `PharmacyService`
- **Exact File Path:** `CurexMind.API/Services/PharmacyService.cs`, `CurexMind.API/Errors/PharmacyErrors.cs`
- **Line Number:** `PharmacyService.cs:251-393`, `PharmacyErrors.cs:19, 25`
- **Description:** `DispensePrescriptionAsync` leaves `PrescriptionAlreadyDispensed` and `PatientAllergyContraindicated` as dead code, permits dispensing cancelled prescriptions and arbitrary unprescribed drugs, and allows pharmacists to self-witness controlled substances.
- **Technical Explanation:** `DispensePrescriptionAsync` never checks `prescription.IsCancelled`, existing `PrescriptionDispenseOrders`, or whether `request.Items` match `prescription.Items`. For controlled substances (`lines 265-269, 299-321`), it never checks `request.WitnessUserId != pharmacistUserId` or verifies witness authentication/role, and skips allergy/DDI screening completely.
- **Steps to Reproduce:** Call `POST /api/pharmacy/prescriptions/{id}/dispense` repeatedly on the same or cancelled prescription, passing `WitnessUserId = pharmacistUserId`.
- **Expected Behavior:** Block cancelled/already-dispensed prescriptions, restrict dispensed items/quantities to prescribed lines, require a second distinct authenticated clinician witness for narcotics, and block lethal drug-allergy contraindications.
- **Actual Behavior:** Dispenses unlimited quantities of Schedule II narcotics with self-witnessing and zero allergy checks.
- **Evidence:** `PharmacyService.cs:251-325`, `PharmacyErrors.cs:19, 25` (0 references).
- **Business Impact:** Controlled-substance diversion, DEA/MoH regulatory violations, and potentially fatal adverse drug events.
- **Recommended Solution:** Enforce prescription status/line-item matching, dual-clinician witness verification (`witnessId != pharmacistId` + active role/PIN verification), mandatory allergy screening, and row-versioned stock deduction.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `BE-004` — Inventory FEFO Consumes Expired Batches First & Negative `Quantity` Credits Patient Bills
- **Issue ID:** `BE-004`
- **Title:** Inventory FEFO Stock Deduction Selects Already-Expired Batches First & Unvalidated Negative Quantity Credits Bills
- **Category:** Backend (Clinical Safety & Financial Integrity)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `InventoryAndCssdService`, `InventoryController`
- **Exact File Path:** `CurexMind.API/Services/InventoryAndCssdService.cs`, `CurexMind.API/Controllers/InventoryController.cs`
- **Line Number:** `InventoryAndCssdService.cs:676-729`, `InventoryController.cs:266`
- **Description:** `LogConsumptionAndBillAsync` sorts batches ascending by `ExpiryDate` without excluding expired stock, causing expired medical supplies to be consumed first, while missing validation allows negative `Quantity` to generate negative patient charges.
- **Technical Explanation:** Line `678` runs `.Where(b => ... && b.QuantityOnHand > 0).OrderBy(b => b.ExpiryDate)` without `&& b.ExpiryDate > DateTime.UtcNow`. Furthermore, `POST /api/inventory/consumption/log-and-bill` lacks `IValidator<LogConsumptionAndBillRequest>`; `Quantity = -100` passes `totalAvailable < request.Quantity` and writes `-100 * StandardCostEGP` into `BillingChargeItems`.
- **Steps to Reproduce:** Receive an expired batch (`ExpiryDate` in the past) alongside a valid batch, then call `POST /api/inventory/consumption/log-and-bill`; or pass `Quantity: -10`.
- **Expected Behavior:** FEFO strictly filters `b.ExpiryDate > DateTime.UtcNow` and `Quantity > 0`.
- **Actual Behavior:** Dispenses expired surgical/clinical supplies to patients and allows negative billing credits.
- **Evidence:** `InventoryAndCssdService.cs:676-685, 718-729`.
- **Business Impact:** Patient harm from expired medical consumables and corrupted inventory/billing ledgers.
- **Recommended Solution:** Filter `b.ExpiryDate > DateTime.UtcNow` in all FEFO queries and add `LogConsumptionAndBillRequestValidator` enforcing `Quantity > 0` and non-null notes.
- **Estimated Complexity:** Low (< 2h)

---

## `BE-005` — 11 Dead-Code Clinical Safety Guards (Surgery Sponge Count/Pre-Op, Discharge Clearances, Ward Map 500 Crash)
- **Issue ID:** `BE-005`
- **Title:** Critical Clinical Safety Invariants Left Unimplemented Across Surgery, Inpatient, Lab & Radiology + Ward Map 500 Crash
- **Category:** Backend (Patient Safety)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `SurgeryService`, `InpatientService`, `LaboratoryService`, `RadiologyService`
- **Exact File Path:** `CurexMind.API/Services/SurgeryService.cs`, `CurexMind.API/Services/InpatientService.cs`, `CurexMind.API/Services/LaboratoryService.cs`, `CurexMind.API/Services/RadiologyService.cs`
- **Line Number:** `SurgeryService.cs:319, 350, 652`; `InpatientService.cs:134, 511-580`; `LaboratoryService.cs:210, 325`; `RadiologyService.cs:190`
- **Description:** Nine clinical safety error constants defined in `Errors/*.cs` (alongside 2 in `PharmacyErrors`) are never invoked, permitting unsafe surgical transitions, uncleared discharges, unacquired radiology reports, and a hospital-wide 500 crash on the Ward Bed Map.
- **Technical Explanation:** `SurgeryService` transitions bookings to `InTheater` when `IsClearedForSurgery == false` and to `InPACU` when `SpongesNeedleCountsCorrect == false` (`PreOpNotCleared`, `SafetyChecklistIncomplete`, `AldreteScoreInsufficient` are unused). `InpatientService` ignores pending clearances (`ClearancePending` unused), lets `UpdateBedHousekeeping` mark occupied beds `Available`, and crashes `GetWardBedOccupancyMapAsync` (`activeStays.ToDictionary(s => s.BedId!.Value)`) with `500 ArgumentException` if two stays share a bed. `LaboratoryService` overwrites verified pathology reports and accepts results on rejected specimens; `RadiologyService` signs reports on unacquired studies.
- **Steps to Reproduce:** Call `POST /api/surgeries/{id}/safety-checklist/sign-out` with `SpongesNeedleCountsCorrect = false`, or assign two active stays to one bed and call `GET /api/inpatient/ward-bed-map`.
- **Expected Behavior:** Hard clinical stops prevent unsafe state transitions; Ward Map handles data safely and prevents duplicate active bed assignments.
- **Actual Behavior:** Unsafe transitions succeed with `200 OK`; Ward Map crashes with `500` for all hospital staff.
- **Evidence:** Zero references to `SurgeryErrors.PreOpNotCleared`, `SafetyChecklistIncomplete`, `InpatientErrors.ClearancePending`, `RadiologyErrors.StudyNotAcquired`, `LaboratoryErrors.ReportAlreadyVerified`.
- **Business Impact:** Severe patient safety risk (retained surgical items, uncleared anesthesia/discharges) and ward operations outage.
- **Recommended Solution:** Enforce every defined domain invariant before state transitions, replace `ToDictionary` with `GroupBy(...).First()` + unique DB filtered index on active `BedId`, and deduct/bill surgical consumables.
- **Estimated Complexity:** High (3–5 days)

---

## `BE-006` — EMPI Patient Merge Orphans 18+ Tables (Losing Allergies) & `Unmerge` Restores Zero Records
- **Issue ID:** `BE-006`
- **Title:** EMPI Duplicate Patient Merge Abandons 18+ Clinical Tables (Wiping Drug Allergies) & `Unmerge` Fails to Restore Records
- **Category:** Backend (Data Integrity & Patient Safety)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `EmpiAndPortalService`
- **Exact File Path:** `CurexMind.API/Services/EmpiAndPortalService.cs`
- **Line Number:** Lines `137–266`
- **Description:** Merging duplicate patient charts soft-deletes the source patient while leaving 18+ clinical/financial tables (including `PatientAllergies`) orphaned on the deleted record, and `UnmergePatientRecordsAsync` fails to move any migrated records back.
- **Technical Explanation:** `MergePatientRecordsAsync` (`lines 162-200`) reassigns only 10 tables and sets `source.IsDeleted = true`. All `PatientAllergies`, `PatientConditions`, `VitalSignsRecords`, `PatientDocuments`, `EmergencyContacts`, `LabSpecimens`, `RadiologyStudies`, `EmergencyVisits`, `MedicalClaims`, `PatientCdssAlerts`, and `PatientRiskAlerts` remain tied to the hidden source `PatientId`. Meanwhile, `UnmergePatientRecordsAsync` (`lines 246-266`) only sets `source.IsDeleted = false` because `PatientMergeAudit` stores no entity ID lineage.
- **Steps to Reproduce:** Record a penicillin allergy on Patient Source, merge Source into Target via `POST /api/empi/merge`, and query Target's allergies (`0` allergies returned); then call `POST /api/empi/unmerge/{auditId}` (encounters remain on Target).
- **Expected Behavior:** Merge atomically migrates all 28+ patient-referencing tables inside a transaction and logs exact `(TableName, RecordId)` lineage so `Unmerge` accurately restores them.
- **Actual Behavior:** Documented life-threatening allergies disappear from the surviving patient's chart, and unmerge corrupts both charts.
- **Evidence:** `EmpiAndPortalService.cs:162-205, 246-266`.
- **Business Impact:** High risk of fatal allergic reactions after chart deduplication and irreversible clinical record corruption.
- **Recommended Solution:** Reassign all patient-dependent tables inside a transaction with structured `PatientMergeLineageItem` audit rows, and restore by lineage IDs during `Unmerge`.
- **Estimated Complexity:** High (3–5 days)

---

## `BE-007` — Missing `IValidator<UpdateDoctorScheduleRequest>` Enables `SlotDurationMinutes <= 0` Infinite-Loop DoS (+40 Unvalidated DTOs)
- **Issue ID:** `BE-007`
- **Title:** Missing Request Validation Enables `SlotDurationMinutes <= 0` Infinite-Loop CPU/OOM DoS & Leaves 40+ Endpoints Unvalidated
- **Category:** Backend (Reliability / Availability)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `DoctorScheduleController`, `DoctorScheduleService`, Global MVC Validation Pipeline
- **Exact File Path:** `CurexMind.API/Controllers/DoctorScheduleController.cs`, `CurexMind.API/Services/DoctorScheduleService.cs`, `CurexMind.API/Extentions/DI.cs`
- **Line Number:** `DoctorScheduleController.cs:73`, `DoctorScheduleService.cs:324-333`, `DI.cs:26`
- **Description:** `PUT /api/doctor-schedules/{scheduleId}` lacks a validator; setting `SlotDurationMinutes = 0` causes `GetAvailableSlotsAsync` to enter an infinite `while` loop that hangs CPU and crashes the API process with `OutOfMemoryException`. Across the API, 40+ `POST`/`PUT` endpoints similarly lack `IValidator<T>` execution.
- **Technical Explanation:** `DI.cs:26` registers FluentValidation validators without an automatic MVC action filter. `UpdateDoctorScheduleRequest` has no validator; when `SlotDurationMinutes <= 0`, `duration = TimeSpan.FromMinutes(0)` causes `while (current.Add(duration) <= schedule.EndTime)` (`DoctorScheduleService.cs:326`) to append slots infinitely to `slots` list until OOM!
- **Steps to Reproduce:** Update a doctor schedule with `"slotDurationMinutes": 0`, then call `GET /api/doctor-schedules/available-slots`.
- **Expected Behavior:** Global FluentValidation `IAsyncActionFilter` validates every request DTO (`SlotDurationMinutes` between `5` and `240`), and `GetAvailableSlotsAsync` guards `if (schedule.SlotDurationMinutes <= 0) break;`.
- **Actual Behavior:** Unbounded CPU spin and process crash (`OutOfMemoryException`), plus NRE 500s across unvalidated DTOs.
- **Evidence:** `DoctorScheduleController.cs:73`, `DoctorScheduleService.cs:324-333`.
- **Business Impact:** Single malformed API request takes down the entire hospital backend process.
- **Recommended Solution:** Add a defensive `SlotDurationMinutes <= 0` guard in `DoctorScheduleService.cs:324`, create missing validators (including `UpdateDoctorScheduleRequestValidator`), and register a global FluentValidation action filter in `DI.cs`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-001` — All 4 Management Lists (`/patients`, `/appointments`, `/stays`, `/invoices`) & Doctor Reviews Crash on `200 OK`
- **Issue ID:** `FE-001`
- **Title:** All 4 Management List Pages & Doctor Profile Reviews Crash Immediately on Load with Unhandled `TypeError`
- **Category:** Frontend
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Live Browser Verified
- **Affected Component:** Management Portal Lists & Patient Doctor Detail Page
- **Exact File Path:** `CurexMind.Web/src/app/(management)/patients/page.tsx`, `appointments/page.tsx`, `stays/page.tsx`, `invoices/page.tsx`, `src/app/(patient)/patient/doctors/[id]/page.tsx`
- **Line Number:** `patients/page.tsx:258`, `appointments/page.tsx:39,149`, `stays/page.tsx:32,143`, `invoices/page.tsx:125`, `patient/doctors/[id]/page.tsx:242`
- **Description:** Opening `/patients`, `/appointments`, `/stays`, `/invoices`, or any doctor profile with reviews (`/patient/doctors/00635742-...`) against the live API immediately crashes the Next.js page with an unhandled `TypeError`.
- **Technical Explanation:**
  1. `/appointments` & `/stays` evaluate `response.data?.items ?? response.data ?? []` on `{ data: [...] }` and `{ stays: [...] }`, setting state to a non-array object so `.map()` throws `TypeError: *.map is not a function`.
  2. `/patients` & `/invoices` call `patient.id.substring(...)` and `inv.id.substring(...)`, whereas the API returns `patientId` and `invoiceId` (`undefined.substring` -> `TypeError`).
  3. `/patient/doctors/[id]` calls `rev.reviewerName.substring(0, 2)`, whereas `ReviewResponse` returns `patientName`.
- **Steps to Reproduce:** Start `CurexMind.API` and `CurexMind.Web`, sign in as `Admin@mohamed.com`, and click Patients, Appointments, Invoices, or Stays in the sidebar.
- **Expected Behavior:** Tables render paginated records cleanly with typed DTO mappings and error boundaries.
- **Actual Behavior:** Full-page crash on all 5 screens immediately after `200 OK` network responses.
- **Evidence:** Live browser screenshots `evidence/screenshots/step_35.png`, `step_44.png`, `step_50.png`, and live browser audit log.
- **Business Impact:** 80% of the Management Portal and reviewed doctor profiles are completely unusable in production.
- **Recommended Solution:** Extract `response.data?.data` / `response.data?.stays`, map `patientId` / `invoiceId` / `appointmentId` / `stayId` / `patientName` accurately using strict TypeScript interfaces aligned with C# response DTOs, and add route `error.tsx` boundaries.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-002` — Silent Error Swallowing Shows Fake `"Success!"` on Failed Discharge/Cancel & Invents Fake Doctors
- **Issue ID:** `FE-002`
- **Title:** Silent Error Swallowing Displays Deceptive `"Success!"` Modals on Failed Bed Discharges/Cancellations & Fabricates Fallback Doctors
- **Category:** Frontend (Clinical Reliability)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Inpatient Stays List, Patient Appointments, Booking & Payment Pages
- **Exact File Path:** `CurexMind.Web/src/app/(management)/stays/page.tsx`, `src/app/(patient)/patient/appointments/page.tsx`, `patient/book/page.tsx`, `patient/payment/[id]/page.tsx`
- **Line Number:** `stays/page.tsx:65-79`, `patient/appointments/page.tsx:126-149`, `patient/book/page.tsx:84-94`, `patient/payment/[id]/page.tsx:61-70`
- **Description:** Multiple `catch` blocks swallow HTTP errors and intentionally display fake green success notifications or invent fictional doctors/appointments so UI flows appear to succeed when backend mutations actually failed.
- **Technical Explanation:** `stays/page.tsx:65-79` calls non-existent `PUT /api/Stay/${id}/checkout` and inside `catch` calls `Swal.fire('Success!', 'Discharge registered.', 'success')`. `patient/appointments/page.tsx:126-149` catches failed `DELETE` calls, hides the appointment via `localStorage('cancelled_appts')`, and alerts `"تم إلغاء الموعد بنجاح"`. `book/page.tsx` and `payment/[id]/page.tsx` invent `'سارة محمد'` and `'Dr. Ahmed Hassan'` (`200 جنيه`) on fetch errors.
- **Steps to Reproduce:** Trigger bed checkout on `/stays` or cancel an appointment when the API returns 4xx/5xx.
- **Expected Behavior:** Failed API calls surface clear localized error messages without mutating UI state or fabricating clinical entities (`UI_UX_RULES.md` §7.3).
- **Actual Behavior:** Staff and patients receive false confirmation that discharges or cancellations succeeded when database state is unchanged.
- **Evidence:** `stays/page.tsx:72-79`, `patient/appointments/page.tsx:128-149`.
- **Business Impact:** Severe operational confusion — beds believed vacant remain occupied, appointments believed cancelled remain billed/scheduled, and payments target fictional fallback data.
- **Recommended Solution:** Delete all fake success/mock-entity fallbacks in `catch` blocks immediately and wire bed discharge to the real backend update/discharge endpoint.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `FE-003` — Concurrent `401` Refresh-Token Race Triggers Backend Replay Detection & Wipes User Sessions
- **Issue ID:** `FE-003`
- **Title:** Missing `401` Refresh Queue in `apiClient.ts` Triggers Backend Token-Replay Lockout + Premature Token Wipe on Reload
- **Category:** Frontend (Authentication & Session Stability)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `apiClient.ts`, `authStore.ts`
- **Exact File Path:** `CurexMind.Web/src/api/apiClient.ts`, `CurexMind.Web/src/store/authStore.ts`
- **Line Number:** `apiClient.ts:25-51`, `authStore.ts:127-145`
- **Description:** Concurrent requests hitting an expired JWT simultaneously submit the same `refreshToken` without queuing, causing `AuthService` to detect token reuse and revoke all user sessions; meanwhile `authStore.initialize()` deletes valid `refreshToken`s on reload if the access token expired.
- **Technical Explanation:** Pages firing parallel requests (`Promise.all` / multiple `useEffect`s) hit `apiClient.ts` response interceptor simultaneously on `401`. Without a shared `refreshPromise` / `failedQueue`, the 2nd request sends the just-rotated `refreshToken` to `AuthService.GenerateRefreshTokenAsync` (`AuthService.cs:152-161`), which treats `RevokedOn != null` as token theft and revokes every token for the user. Additionally, `authStore.ts:138-143` wipes `refreshToken` from `localStorage` instead of refreshing when `decoded.exp * 1000 < Date.now()`.
- **Steps to Reproduce:** Let a 60-minute JWT expire (or set `ExpirationPerMinutes = 1`), navigate to `/patients/add` or `/patients/[id]` (which fires 2–3 parallel GETs), or reload the browser tab.
- **Expected Behavior:** Singleton `refreshPromise` queues concurrent 401s (`FRONTEND_RULES.md` §5.2), and `initialize()` refreshes expired access tokens when a valid `refreshToken` exists.
- **Actual Behavior:** Immediate forced logout and full session revocation across all devices.
- **Evidence:** `apiClient.ts:25-51`, `authStore.ts:138-143`, `AuthService.cs:152-161`.
- **Business Impact:** Clinicians lose active sessions mid-workflow (risking lost clinical notes) whenever access tokens expire.
- **Recommended Solution:** Implement a singleton `refreshTokenPromise` queue in `apiClient.ts` and trigger silent token refresh inside `authStore.initialize()` when `token` is expired but `refreshToken` is present.
- **Estimated Complexity:** Low (< 2h)

---

## `DB-001` — Suppressed `PendingModelChangesWarning` Masks Missing `ClinicalOrderSets` Table (`500`) & `NationalId` Truncation
- **Issue ID:** `DB-001`
- **Title:** Suppressed `PendingModelChangesWarning` Masks Missing `ClinicalOrderSets` Table (`HTTP 500`), Missing Audit Columns, & `NationalId` Ciphertext Truncation
- **Category:** Database
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Runtime Verified
- **Affected Component:** `DI.cs`, `ApplicationDbContext`, `Migrations/`, `PatientConfiguration`
- **Exact File Path:** `CurexMind.API/Extentions/DI.cs`, `CurexMind.API/EntitiesConfigurations/PatientConfiguration.cs`, `CurexMind.API/Migrations/ApplicationDbContextModelSnapshot.cs`
- **Line Number:** `DI.cs:85`, `PatientConfiguration.cs:21-45, 90-109`
- **Description:** Suppressing `RelationalEventId.PendingModelChangesWarning` hid major unmigrated schema changes, causing live SQL Server `500 Invalid object name 'ClinicalOrderSets'` crashes, silent audit-log failures (`Invalid column name 'CorrelationId'`), and `nvarchar(14)` truncation crashes on encrypted `Patients.NationalId`.
- **Technical Explanation:** Random-IV encryption inside `PatientConfiguration.HasData` caused snapshot drift on every build, prompting developers to suppress `PendingModelChangesWarning`. Subsequently added entities (`ClinicalOrderSet`, `ClinicalOrderSetItem`), audit columns (`ResourceName`, `CorrelationId`), and widened encrypted column lengths (`NationalId` `14 -> 500`) were never migrated into `Migrations/`.
- **Steps to Reproduce:** Start `CurexMind.API` against `ClinicDb`, authenticate as `Admin@mohamed.com`, and call `GET /api/doctor-workbench/order-sets`.
- **Expected Behavior:** EF Core migrations match `ApplicationDbContext` 1:1 with zero suppressed model warnings (`BACKEND_RULES.md` §4.3).
- **Actual Behavior:** Live API probe returned `500 Internal Server Error: Invalid object name 'ClinicalOrderSets'`.
- **Evidence:** `evidence/test-outputs/live-api-authenticated-probes.txt`, `DI.cs:85`.
- **Business Impact:** Clinical order sets crash 100% on SQL Server, HIPAA audit logs silently drop, and patient registration truncates on migrated databases.
- **Recommended Solution:** Remove `HasData` over random-IV encrypted fields, re-enable `PendingModelChangesWarning`, and generate a clean reconciliation migration creating `ClinicalOrderSets`, adding `MedicalRecordAuditLogs` columns, and widening `Patients` encrypted columns.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DB-002` — Random-IV Encryption Without Blind Indexes Breaks SQL Equality, `LIKE` Search & Unique Constraints
- **Issue ID:** `DB-002`
- **Title:** Non-Deterministic Random-IV Encryption on `NationalId` & `PassportNumber` Breaks Uniqueness Constraints, Lookups, & Search
- **Category:** Database
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** `AesEncryptionService`, `PatientConfiguration`, `PatientService`
- **Exact File Path:** `CurexMind.API/Helpers/AesEncryptionService.cs`, `CurexMind.API/EntitiesConfigurations/PatientConfiguration.cs`, `CurexMind.API/Services/PatientService.cs`
- **Line Number:** `AesEncryptionService.cs:39`, `PatientConfiguration.cs:55-63`, `PatientService.cs:60, 64, 225, 230, 319-320`
- **Description:** Encrypting `NationalId` and `PassportNumber` with a fresh random IV on every call renders SQL equality (`==`), `LIKE` (`.Contains()`), and unique indexes (`IX_Patient_NationalId`, `IX_Patient_PassportNumber`) 100% non-functional on SQL Server.
- **Technical Explanation:** Two encryptions of `"29812345678901"` produce completely different ciphertexts. Therefore, `AnyAsync(p => p.NationalId == request.NationalId)` encrypts the parameter with a new IV that never matches stored ciphertexts, `Contains(search)` searches Base64 noise, and SQL unique indexes allow unlimited duplicate National IDs!
- **Steps to Reproduce:** Insert two patients with the same `NationalId` on SQL Server (after widening column length) and search `/api/Patients?search=29812345678901`.
- **Expected Behavior:** Deterministic keyed blind-index columns (`NationalIdHash = HMACSHA256(key, id)`) enforce uniqueness and exact-match lookups alongside random-IV `AesGcm` ciphertexts.
- **Actual Behavior:** Duplicate national IDs are accepted and national ID search returns 0 results.
- **Evidence:** `AesEncryptionService.cs:39`, `PatientService.cs:60, 319`.
- **Business Impact:** Proliferation of duplicate patient charts (EMPI corruption) and broken front-desk patient lookup by National ID/Passport.
- **Recommended Solution:** Add `NationalIdHash` and `PassportNumberHash` (`char(64)`) columns with filtered unique indexes (`WHERE [IsDeleted] = 0`) and rewrite `PatientService` uniqueness/search queries against the blind-index hashes.
- **Estimated Complexity:** High (3–5 days)

---

## `DB-003` — Zero Optimistic Concurrency Tokens (`RowVersion` / `[Timestamp]`) Across All 82 Entities
- **Issue ID:** `DB-003`
- **Title:** Complete Absence of Optimistic Concurrency Tokens (`RowVersion`) Across All 82 Database Entities
- **Category:** Database (Concurrency & Data Integrity)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** All Domain Entities & Configurations
- **Exact File Path:** `CurexMind.API/Entities/*.cs`, `CurexMind.API/EntitiesConfigurations/*.cs`
- **Line Number:** N/A (Systemic across all 47 entity files)
- **Description:** Zero domain entities define a SQL Server `rowversion` (`[Timestamp] byte[] RowVersion`) concurrency token, exposing inventory stock, narcotic batches, inpatient beds, invoices, cash drawers, and appointments to lost updates.
- **Technical Explanation:** Services read mutable counters (`QuantityAvailable`, `QuantityOnHand`, `PaidAmountEGP`, `TotalCashCollected`, `Bed.Status`), modify them in C# memory, and call `SaveChangesAsync()` without `WHERE RowVersion = @p0` concurrency checks. Concurrent requests silently overwrite each other.
- **Steps to Reproduce:** Dispatch two parallel `DispensePrescription` or `CollectInvoicePayment` requests against the same batch/invoice.
- **Expected Behavior:** EF Core includes `RowVersion` in `UPDATE` predicates, throwing `DbUpdateConcurrencyException` on conflicting writes so the service retries or returns `409 Conflict`.
- **Actual Behavior:** Last writer wins silently, corrupting stock counts, bed assignments, and financial totals.
- **Evidence:** Grep across `CurexMind.API/Entities/` and `EntitiesConfigurations/` shows `0` occurrences of `RowVersion`, `IsRowVersion`, or `[Timestamp]`.
- **Business Impact:** Negative physical drug/supply inventory, double-assigned hospital beds, and misstated cash/invoice balances.
- **Recommended Solution:** Add `public byte[] RowVersion { get; set; } = [];` configured with `.IsRowVersion()` to `Auditable` (or at minimum `Bed`, `Stay`, `Appointment`, `MedicationInventoryBatch`, `InventoryStockBatch`, `Invoice`, `CashDrawerShift`, `MedicalClaim`) and handle `DbUpdateConcurrencyException`.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `DB-004` — Cascade Role Wipe in Migration `20260902085606` & `DeleteBehavior.Cascade` on Audit Logs, Payments & Invoices
- **Issue ID:** `DB-004`
- **Title:** Destructive Cascade Role Wipe in Migration `20260902085606` & Physical `Cascade` Delete on HIPAA Audit Logs, Payments & Invoices
- **Category:** Database (Data Loss Risk)
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** EF Core Migrations & Relationship Configurations
- **Exact File Path:** `CurexMind.API/Migrations/20260902085606_AddPhase3To18HospitalEntities.cs`, `EntitiesConfigurations/PatientRiskAlertConfiguration.cs`, `PaymentConfiguration.cs`, `Migrations/20251227204748_init.cs`
- **Line Number:** `20260902085606_*.cs:20-29`, `PatientRiskAlertConfiguration.cs:52-55`, `PaymentConfiguration.cs:38-41`, `20251227204748_init.cs:375-386, 547-552`
- **Description:** Migration `20260902085606` deletes `Admin` and `Patient` role rows in `Up()`, cascade-wiping existing `AspNetUserRoles` assignments, while foreign keys on `MedicalRecordAuditLogs`, `Payments`, and `Invoices` are configured with `DeleteBehavior.Cascade`.
- **Technical Explanation:** `DeleteData("AspNetRoles", ...)` at lines `20–29` triggers `ON DELETE CASCADE` on `AspNetUserRoles`, stripping roles from all existing users prior to that migration. Separately, `MedicalRecordAuditLog -> Patient`, `Payment -> Appointment/Patient`, and `Invoice -> Clinic/Doctor` use `Cascade`, so a physical parent delete wipes legal audit trails and financial ledgers.
- **Steps to Reproduce:** Inspect `20260902085606_AddPhase3To18HospitalEntities.cs:20-29` and `PatientRiskAlertConfiguration.cs:52-55`.
- **Expected Behavior:** Migrations use `UpdateData` instead of `DeleteData`+`InsertData` on referenced PKs, and all clinical/financial/audit FKs use `DeleteBehavior.Restrict`.
- **Actual Behavior:** Role assignments are wiped on upgrade, and audit/financial tables cascade-delete.
- **Evidence:** `20260902085606_*.cs:20-29`, `PatientRiskAlertConfiguration.cs:54`.
- **Business Impact:** Mass loss of user role assignments during database migration and potential destruction of immutable legal/financial records.
- **Recommended Solution:** Change `DeleteBehavior.Cascade` to `DeleteBehavior.Restrict` across `MedicalRecordAuditLogs`, `Payments`, `Invoices`, `Patient` clinical sub-entities, and `Clinics -> Rooms -> Beds` via a new migration, and replace `DeleteData`+`InsertData` in pre-production migration scripts.
- **Estimated Complexity:** Medium (0.5–2 days)

---

## `QA-001` — 100% `UseInMemoryDatabase` Across All 255 xUnit Tests Masks SQL Server Crashes, FKs & Encryption Bugs
- **Issue ID:** `QA-001`
- **Title:** 100% Reliance on EF Core `UseInMemoryDatabase` Across All 255 Backend Tests Masks Catastrophic Relational Failures
- **Category:** QA & Automated Testing
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Runtime Verified
- **Affected Component:** `CurexMind.Tests` Infrastructure
- **Exact File Path:** `CurexMind.Tests/Fixtures/CustomWebApplicationFactory.cs`, `CurexMind.Tests/Fixtures/TestDbContextFactory.cs`
- **Line Number:** `CustomWebApplicationFactory.cs:69-72`, `TestDbContextFactory.cs:9-32`
- **Description:** All 255 xUnit tests execute against EF Core's non-relational InMemory provider (ignoring `TransactionIgnoredWarning`), allowing 100% of backend tests to pass while core workflows crash on SQL Server.
- **Technical Explanation:** `UseInMemoryDatabase` ignores foreign keys, column max lengths (`nvarchar(14)`), SQL Server retry execution strategies (`AppointmentService` crash), missing migrations (`ClinicalOrderSets` 500 crash), value converter SQL translation (`EncryptedStringConverter` random-IV query failure), and synthetic test JWT `UserId` FK violations (`CustomWebApplicationFactory.cs:413-488`). `TestDbContextFactory.CreateSqliteDbContext()` has zero callers.
- **Steps to Reproduce:** Compare `dotnet test` (`255/255 Passed`) against live SQL Server `GET /api/doctor-workbench/order-sets` (`500 Invalid object name 'ClinicalOrderSets'`).
- **Expected Behavior:** Integration tests run against real SQL Server (Testcontainers / LocalDB) or relational SQLite applying actual EF migrations (`Database.MigrateAsync()`).
- **Actual Behavior:** High false-confidence green test suite hiding multiple fatal SQL Server defects.
- **Evidence:** `evidence/test-outputs/dotnet-test-release.txt` vs `evidence/test-outputs/live-api-authenticated-probes.txt`.
- **Business Impact:** Severe production outages slip undetected past CI/CD into clinical environments.
- **Recommended Solution:** Migrate `CustomWebApplicationFactory` to SQL Server LocalDB / Testcontainers `MsSqlContainer` executing `Database.MigrateAsync()`, and seed valid `AspNetUsers` rows for all test role clients.
- **Estimated Complexity:** High (3–5 days)

---

## `PERF-001` — `GET /api/Staff` Times Out (`>15,008 ms` Measured) via Full `AspNetUsers` Scan + N+1 `GetRolesAsync` + Eager `RefreshToken` Join
- **Issue ID:** `PERF-001`
- **Title:** `GET /api/Staff` Hangs and Times Out (`>15,008 ms` Measured Live) Due to Full `AspNetUsers` Scan, Sequential `GetRolesAsync` N+1 Loop, & Eager `RefreshToken` Join
- **Category:** Performance
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Runtime Measured
- **Affected Component:** `StaffService.GetAllAsync`, `ApplicationUser.RefreshTokens`
- **Exact File Path:** `CurexMind.API/Services/StaffService.cs`, `CurexMind.API/EntitiesConfigurations/UserConfiguration.cs`
- **Line Number:** `StaffService.cs:59-98`
- **Description:** Calling `GET /api/Staff` against local SQL Server timed out at `15,008 ms` because `StaffService.GetAllAsync` loads every user (including all patients and their `OwnsMany<RefreshToken>` collections) into memory and runs a separate SQL `GetRolesAsync` query per user inside a `foreach` loop.
- **Technical Explanation:** `await query.OrderBy(u => u.FullName).ToListAsync()` materializes all `AspNetUsers` joined with `RefreshToken`, then loops `foreach (var user in users) { var userRoles = await _userManager.GetRolesAsync(user); }` before filtering out `Patient` users and paginating with in-memory `.Skip().Take()`.
- **Steps to Reproduce:** Authenticate as `Admin@mohamed.com` and send `GET http://localhost:5252/api/Staff` with a 15-second timeout.
- **Expected Behavior:** Single projected SQL query joining `Users`, `UserRoles`, and `Roles` (`WHERE Role.Name != 'Patient'`) with `.AsNoTracking()` and SQL `OFFSET/FETCH`, completing in `< 50 ms`.
- **Actual Behavior:** Timed out after `15,008 ms` (`The operation has timed out`).
- **Evidence:** `evidence/test-outputs/live-api-authenticated-probes.txt`, `StaffService.cs:59-98`, `evidence/logs/api-startup-ef-warnings.log`.
- **Business Impact:** Staff directory endpoint is completely unusable and exhausts SQL Server connections under load.
- **Recommended Solution:** Rewrite `StaffService.GetAllAsync` as a single EF LINQ join over `_context.Users`, `_context.UserRoles`, and `_context.Roles` with SQL-side filtering/pagination, and convert `RefreshToken` from an eager `OwnsMany` collection into an explicit separate `DbSet<RefreshToken>`.
- **Estimated Complexity:** Low (< 2h)

---

## `DEVOPS-001` — `docker-compose up` Crashes Out-of-the-Box (Missing `Jwt__Key`, Unmigrated DB, Broken `NEXT_PUBLIC_API_URL=http://api:5252`)
- **Issue ID:** `DEVOPS-001`
- **Title:** `docker-compose up` Fails Out-of-the-Box Due to Missing `Jwt__Key`, Unmigrated `CurexMindDb`, Broken `NEXT_PUBLIC_API_URL=http://api:5252`, & Hardcoded `SA_PASSWORD`
- **Category:** DevOps & Infrastructure
- **Severity:** CRITICAL
- **Confidence Level:** Confirmed — Code Verified
- **Affected Component:** Container Orchestration (`docker-compose.yml`, `DI.cs`, `Program.cs`, `CurexMind.Web/Dockerfile`)
- **Exact File Path:** `docker-compose.yml`, `CurexMind.API/Extentions/DI.cs`, `CurexMind.API/Program.cs`, `CurexMind.Web/Dockerfile`
- **Line Number:** `docker-compose.yml:10, 26-47`, `DI.cs:121-124`, `Program.cs:114`, `CurexMind.Web/Dockerfile:12-16`
- **Description:** Running the documented Quickstart command `docker-compose up -d --build` puts `curexmind-api` into a startup crash loop and misconfigures client-to-API networking in `curexmind-web`.
- **Technical Explanation:**
  1. `docker-compose.yml` omits `Jwt__Key`, while `appsettings.json` sets `"Key": ""`, triggering `InvalidOperationException` at `DI.cs:123` on startup.
  2. `Program.cs:114` calls `DbSeeder.EnsureCoreDataAsync` without running `dbContext.Database.MigrateAsync()` and without a SQL Server `healthcheck` wait, crashing on empty `CurexMindDb`.
  3. `NEXT_PUBLIC_API_URL=http://api:5252` is set at runtime instead of Docker `ARG` build time (baking `.env.local` instead), and `http://api:5252` is unreachable from a user's host browser.
  4. `SA_PASSWORD` is hardcoded in `docker-compose.yml:10, 29`.
- **Steps to Reproduce:** Inspect `docker-compose.yml:26-47` alongside `DI.cs:121` and `Program.cs:111-115`.
- **Expected Behavior:** `docker-compose up -d --build` waits for healthy SQL Server, applies migrations, injects secrets from `.env.example`/`.env`, and exposes a browser-resolvable API URL (or Next.js `/api/*` rewrite proxy).
- **Actual Behavior:** Immediate API startup crash loop and broken container networking.
- **Evidence:** `docker-compose.yml:26-47`, `DI.cs:121-124`, `Program.cs:114`.
- **Business Impact:** Containerized evaluation, staging, and production deployments fail immediately.
- **Recommended Solution:** Add `.env` interpolation for `SA_PASSWORD`, `Jwt__Key`, and `Encryption__Key`; add `mssql` `healthcheck` + `condition: service_healthy`; run controlled schema migration before `EnsureCoreDataAsync`; and configure Next.js `rewrites()` (`/api/:path* -> ${INTERNAL_API_URL}/api/:path*`) so client calls work seamlessly across Docker and browser hosts.
- **Estimated Complexity:** Low (< 2h)
