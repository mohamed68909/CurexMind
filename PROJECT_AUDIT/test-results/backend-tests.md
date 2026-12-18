# Backend Unit & Security Test Results (`CurexMind.Tests`)

## 1. Execution Summary
- **Command:** `dotnet test CurexMind.sln --no-build -c Release`
- **Framework:** xUnit `2.8.2` on `.NET 9.0.19` (`VSTest 18.0.1`)
- **Total Suite Result:** **255 Total | 255 Passed | 0 Failed | 0 Skipped** (`37.89s`)
- **Raw Log:** `../evidence/test-outputs/dotnet-test-release.txt`

---

## 2. Unit & Security Test Breakdown

| Subfolder | Test Classes | Focus Areas | Status | Critical Audit Observations |
|---|:---:|---|:---:|---|
| `Unit/Services/*` | 15 | `Account`, `Appointment`, `ArabicPatientSearch`, `Auth`, `ClinicalOrderSet`, `Doctor`, `FieldLevelEncryption`, `Invoice`, `LiveQueueHub`, `MedicalPdfReport`, `MedicalRecordAuditLog`, `Patient`, `Payment`, `RealTimeMedicationScreening`, `Stay` | Passed | **22 of 35 backend services** and **all 25 FluentValidation files** have **0 unit tests** (`QA-005`). |
| `Unit/SoftDeleteFilterTests.cs` | 1 | Soft-delete global query filter check | Passed | Does not test `Payment`, `Operation`, or `ApplicationRole` (which lack filters — `DB-007`). |
| `Security/AppointmentBolaTests.cs` | 1 | Patient BOLA check on `AppointmentsController` | Passed | Covers only `AppointmentsController`; **21 IDOR routes** in Phase 3–18 controllers lack BOLA tests (`SEC-004`). |
| `Security/SeedSecurityTests.cs` | 1 | Admin-only check on `SeedController` | Passed *(21s!)* | Single test inserts ~2,740 entities in `21s` (`55%` of total test runtime) and misses `DbSeeder.cs:180` assigning `Admin` to 50 mock doctors (`SEC-006`). |

---

## 3. False-Positive Unit Tests Identified (`QA-003`)

1. **`FieldLevelEncryptionTests.EfCore_PatientNationalIdAndAddress_AreEncryptedTransparently` (`Unit/Services/FieldLevelEncryptionTests.cs:58-83`):**
   - **Defect:** Inserts a `Patient` into `EF Core InMemory` and reads it back from the **exact same tracked `DbContext`** (`savedPatient.NationalId.Should().Be("29901011234567")`). Because `InMemory` never executes SQL value conversion or `nvarchar(14)` length constraints, this test passes even if encryption is completely removed or broken (`SEC-007`, `DB-001`, `DB-002`).
2. **`LiveQueueHubTests.cs` (`Unit/Services/LiveQueueHubTests.cs`):**
   - **Defect:** Verifies `QueueNotificationService` invokes `Clients.All.PatientCalled(...)` — enshrining the **unauthenticated hospital-wide PHI broadcast vulnerability (`SEC-002`)** as expected behavior!
