# Phase 5 — Application Security & Medical Privacy Audit Report

**Security Score:** **22 / 100**  
**Audited Standards:** OWASP Top 10 (2021/2025), OWASP API Security Top 10, HIPAA Technical Safeguards, Project `SECURITY_RULES.md`  
**Total Security Issues:** **18** (`10 Critical`, `6 High`, `2 Medium`)

> **Redaction Statement:** All discovered passwords, PBKDF2 password hashes, MSDeploy credentials, and hardcoded encryption keys have been redacted as `[REDACTED]`. No external or production hosts (`runasp.net`, `netlify.app`) were probed or attacked.

---

## 1. Classification by Evidence & Certainty

| Classification | Issue IDs | Count |
|---|---|:---:|
| **Confirmed Vulnerability (Runtime or Deterministic Code Proof)** | `SEC-001`–`SEC-014`, `SEC-016`, `SEC-018` | **16** |
| **Potential Vulnerability (Requires Stored Input / XSS Trigger)** | `SEC-015` | **1** |
| **Configuration Concern / Defense-in-Depth Weakness** | `SEC-017` | **1** |

---

## 2. OWASP Top 10 & API Security Findings

### A01:2021 / API1 & API5 — Broken Access Control, Privilege Escalation & IDOR (`CRITICAL`)
1. **Unauthenticated SignalR PHI Broadcast (`SEC-002` — Confirmed):**
   - `CurexMind.API/Hubs/QueueDisplayHub.cs:5` lacks `[Authorize]`, `Program.cs:109` maps `/hubs/live-queue` anonymously, and `QueueNotificationService.cs:32` calls `_hubContext.Clients.All.PatientCalled(payload)`. Any anonymous socket receives real-time `PatientName`, `MedicalRecordNumber`, `ClinicName` (e.g., Psychiatry/Oncology), and `RoomNumber` across the entire hospital.
2. **Prescription & Protocol Forgery by Any `Patient` (`SEC-003` — Confirmed):**
   - `DoctorWorkbenchController.cs:110-145` (`GET/POST order-sets`, `POST encounters/{encounterId}/apply-order-set/{orderSetId}`) and `EmrCdssController.cs:193-200` (`POST patients/{patientId}/screen-medications`) have `[Authorize]` **without `[HasPermission]`**. Any `Patient` can create `IsGlobalTemplate = true` drug protocols and apply them to **any** encounter (even already signed-off encounters, bypassing allergy screening and issuing signed prescriptions under the encounter doctor's ID).
3. **21 Patient-to-Patient IDOR / BOLA Endpoints (`SEC-004` — Confirmed):**
   - Zero clinical controllers call `User.HasAccessToPatient(...)`. Because `DefaultRoles.Patient` holds `Encounters.View`, `Prescriptions.View`, `DiagnosticOrders.View`, `Telemedicine.View/JoinRoom/ManageRpm`, and `Portal.View/ManageProxy/SendMessages`, Patient A can read/download Patient B's SOAP notes, PDFs, prescriptions, diagnostic orders, live telemedicine `RoomUrl`/`MeetingToken`s, hospital-wide RPM panic alerts, portal messages, and even **grant themselves proxy access to Patient B's chart** via `POST /api/portal/proxy/grant` (`EmpiAndPortalController.cs:79-93`).
4. **Telemedicine Consultation Hijacking & Fee Tampering (`SEC-005` — Confirmed):**
   - `Permissions.cs:484` grants `Patient` `Telemedicine.JoinRoom`, which `TelemedicineController.cs:82-108` uses to guard Doctor-only `sessions/{id}/start` and `sessions/{id}/complete`. Patients can complete consultations, write `DoctorConsultationNotes`, and set `ConsultationFeeEGP = 0` (or `100000` on another patient).
5. **Vertical Privilege Escalation (`Manager -> Admin`) & Seeded Admin Doctors (`SEC-006` — Confirmed):**
   - `StaffRequestValidators.cs:9-19` includes `"Admin"` in `AllowedRoles`, and `StaffService.cs:138-327` allows any `Manager` (`Permissions.Staff.Manage`) to create `Admin` users, promote themselves to `Admin`, or disable existing `Admin` accounts. Meanwhile, `DbSeeder.cs:180` assigns `adminRole.Id` to **all 50 seeded Doctor accounts**.
6. **Clinical Licensing & Segregation-of-Duties Violations (`SEC-012`, `SEC-016` — Confirmed):**
   - `Permissions.cs:440-443` grants `LabTechnician` permission to delete any patient document (`Patients.ManageDocuments`), self-verify pathology (`Laboratory.Verify`), and sign final CT/MRI reports (`Radiology.Report/Addendum/AcknowledgeCritical`).
   - Doctors can self-approve restricted Carbapenem/Colistin antibiotics (`Quality.ManageAsp` shared on request & review, `QualityAndSafetyService.cs:338-367`) and impersonate other doctors (`DoctorWorkflowErrors.UnauthorizedDoctor` is dead code). `Receptionist` holds `MedicalRecords.View` (full SOAP EHR).

### A02:2021 — Cryptographic Failures & Hardcoded Secrets (`CRITICAL`)
1. **Plaintext Production WebDeploy Credentials on Disk (`SEC-001` — Confirmed):**
   - `CurexMind.API/Properties/PublishProfiles/site71393-WebDeploy.pubxml:17-20` and `site80307-WebDeploy.pubxml:17-20` store plaintext WMSVC usernames and passwords (`_SavePWD=true`, `<Password>[REDACTED]</Password>`) with `<AllowUntrustedCertificate>true</AllowUntrustedCertificate>` targeting `curexmind4.runasp.net` and `curexmind1.runasp.net`.
2. **Broken PHI Field-Level Encryption (`SEC-007` — Confirmed):**
   - `PatientConfiguration.cs:13` and `ClinicalEncounterConfiguration.cs:11` instantiate `new EncryptedStringConverter()` with `null`, permanently binding EF Core to `new AesEncryptionService(configuration: null)` and encrypting 100% of PHI with the hardcoded source key `[REDACTED]` (`AesEncryptionService.cs:13`), completely ignoring `Encryption:Key` config!
   - Uses unauthenticated AES-CBC without HMAC/GCM, skips strings prefixed with `"ENC:"`, swallows tampering exceptions in `Decrypt()` (`:88-92`), and leaves 40+ clinical PHI columns (SOAP notes, allergies, HIV/HAI records, psychiatric HPI, radiology/lab text) in plaintext (`DB-007`).
3. **Hardcoded Seed Credentials & Git History Exposure (`SEC-013` — Confirmed):**
   - `DefaultUsers.cs:7-26` and migrations (`20251227204748_init.cs:564`, `20260718171009_AddDefaultPatientUser.cs:14`) embed static Admin/Patient GUIDs, static `SecurityStamp`s, and PBKDF2 hashes with plaintext comments `// [REDACTED]`. Git commit `71f9783` removed DB credentials from `appsettings*.json` without rewriting prior commit history.

### A03:2021 — Injection, Polyglot File Uploads & XSS (`CRITICAL / HIGH`)
- **SQL Injection Check:** All EF Core queries use parameterized LINQ; **no raw SQL string concatenation vulnerabilities were found**.
- **Polyglot File Upload Bypass & Unencrypted PHI in `wwwroot` (`SEC-009` — Confirmed):**
  - `ImageFileService.cs:27-38` validates only the first 2 bytes (`"42-4D"` = ASCII `"BM"`) and **never checks file extensions**, writing `${Guid.NewGuid()}${Path.GetExtension(file.FileName)}` directly into `wwwroot/uploads/{patients|doctors}/` (allowing `BM`-prefixed `.aspx`, `.html`, `.svg` files). `PatientMedicalProfileService.cs:667` writes unencrypted clinical PDFs into `wwwroot/uploads/patient-documents/` and echoes untrusted `file.ContentType`.
- **Stored XSS in Printable Clinical Reports & Error Modal (`SEC-015` — Potential):**
  - Seven services (`BillingAndRcmService`, `EmergencyDepartmentService`, `EmrCdssService`, `LaboratoryService`, `MedicalRecordsService`, `PharmacyService`, `RadiologyService`) interpolate unencoded patient/clinical strings into raw HTML documents; `stays/add/page.tsx:207` passes `errorMsg` into `Swal.fire({ html: errorMsg })`.

### A04:2021 — Insecure Design: Payment Tampering & PCI-DSS Violation (`SEC-008` — CRITICAL)
- `PaymentService.cs:59-75` trusts client-supplied `request.Amount` (`>= 1` EGP) instead of `Doctor.Price` / `Invoice`, immediately marks `PaymentMethod.Wallet` as `PaymentStatus.Success` + `AppointmentStatus.Confirmed` with zero payment verification, resurrects cancelled appointments into double-bookings, and `CurexMind.Web/src/app/(patient)/patient/payment/[id]/page.tsx:264-276` collects raw credit card numbers in an unmasked text box and saves them into `Payment.Notes`!

### A05, A06 & A07 — Rate-Limit Bypass, Vulnerable Packages, Session Flaws & Misconfiguration
- **Live-Verified Rate-Limiter Bypass (`SEC-011` — HIGH):** `Program.cs:70` reads `Request.Headers["X-Forwarded-For"].FirstOrDefault()` directly. Live probing confirmed 6 requests with a static IP returned `429`, while **8 rapid requests rotating `X-Forwarded-For` all returned `401` (zero throttling)**.
- **Vulnerable Packages (`SEC-010` — CRITICAL):** `npm audit` reported **12 CVEs** (`1 Critical` in `next@15.5.24` `GHSA-2464-fhr4-w9xw` RCE / SSG cache poisoning / DoS; `10 High` in `follow-redirects`, `postcss`, `sharp`, `undici`, `picomatch`, `source-map-js`; `1 Moderate` in `@vitest/mocker`); NuGet scan found `1 High` in `CurexMind.Tests` (`SQLitePCLRaw.lib.e_sqlite3@2.1.10`).
- **Session & Header Weaknesses (`SEC-014`, `SEC-017`, `SEC-018`):** Expired JWTs cannot revoke 30-day plaintext refresh tokens on logout (`AuthService.cs:101-105`), frontend logout never calls `revoke-refresh-token`, disabled/password-changed users retain valid sessions for 65 minutes, `SignInAsync` leaks user existence (`401` vs `400`) and sets an Identity cookie, tokens reside in `localStorage`, Swagger runs in Production, HTTP security headers (`CSP`, `HSTS`, `X-Frame-Options`, `X-Content-Type-Options`) are completely absent (verified live), and 4 services leak raw SQL exception strings.
