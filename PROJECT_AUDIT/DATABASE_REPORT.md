# Phase 7 — Database Schema, EF Core & Migrations Audit Report

**Database Score:** **35 / 100**  
**Audited Scope:** `ApplicationDbContext.cs`, 47 Entity files (**82 entities**), 40 EF Core Configuration files, 8 Migrations + `ApplicationDbContextModelSnapshot.cs`  
**Total Database Issues:** **8** (`4 Critical`, `3 High`, `1 Medium`)

---

## 1. Unmigrated Schema Drift & Suppressed `PendingModelChangesWarning` (`DB-001` — CRITICAL)

In `CurexMind.API/Extentions/DI.cs:85`, EF Core 9's migration safety guard was explicitly silenced:
```csharp
options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
```
**Root Cause & Live SQL Server Consequences:**
1. **Random-IV Encryption in `HasData`:** `PatientConfiguration.cs:13, 90-109` runs `EncryptedStringConverter` (which calls `aes.GenerateIV()` on every build) over `HasData(...)` seed rows, mutating the model hash on every compilation.
2. **Missing `ClinicalOrderSets` Tables (Live Verified HTTP 500):** `ClinicalOrderSet` and `ClinicalOrderSetItem` (`ApplicationDbContext.cs:150-151`) were added without generating a migration. Live probe `GET /api/doctor-workbench/order-sets` against `ClinicDb` crashed with **HTTP 500: `Invalid object name 'ClinicalOrderSets'`** (`evidence/test-outputs/live-api-authenticated-probes.txt`).
3. **Missing Audit Columns (`Invalid column name 'CorrelationId'`):** `MedicalRecordAuditLog.ResourceName` and `CorrelationId` (`PatientRiskAlert.cs:41-42`) do not exist in `20260902085606_AddPhase3To18HospitalEntities.cs`. Because `MedicalRecordsService.LogAuditEntryAsync` (`:424-447`) catches all `Exception`s, **100% of HIPAA clinical audit log writes fail silently on SQL Server** while poisoning the `ChangeTracker`!
4. **Encrypted Column Truncation Crash (`Error 8152`):** `PatientConfiguration.cs:21-45` widened `NationalId` (`500`), `PassportNumber` (`500`), `Address` (`1000`), and `Notes` (`2000`) for AES ciphertexts **without migrating the database**, leaving `Patients.NationalId` as `nvarchar(14)` in SQL Server while a 14-digit National ID encrypts to **48 characters (`"ENC:" + 44 Base64`)**!
5. **`DeleteBehavior` & Index Drift:** `IX_Appointment_Doctor_Date_Time` and 15+ `DeleteBehavior.SetNull` updates in `EntitiesConfigurations/*.cs` remain unmigrated (`Restrict` in SQL).

---

## 2. Broken Encrypted Queries, Concurrency & Destructive Cascades

### 2.1 Random-IV Encryption Breaks SQL Equality, `LIKE` & Unique Indexes (`DB-002` — CRITICAL)
Because `AesEncryptionService.cs:39` generates a random 16-byte IV with **no deterministic HMAC blind-index column**:
- `PatientService.cs:60, 64, 225, 230`: `AnyAsync(p => p.NationalId == request.NationalId)` encrypts the input with a fresh random IV and compares ciphertexts in SQL — **returning `false` 100% of the time**!
- `PatientService.cs:319-320`: `.Where(x => x.NationalId.Contains(s))` runs SQL `LIKE` over Base64 AES ciphertexts — **matching nothing**!
- Unique SQL indexes `IX_Patient_NationalId` and `IX_Patient_PassportNumber` (`PatientConfiguration.cs:55-63`) **cannot prevent duplicate National IDs or Passports** because identical plaintexts encrypt to distinct ciphertexts!

### 2.2 Zero Optimistic Concurrency Tokens Across All 82 Entities (`DB-003` — CRITICAL)
Zero entities define `[Timestamp] public byte[] RowVersion` or `.IsRowVersion()`. High-contention tables (`Appointment`, `Bed`, `MedicationInventoryBatch`, `InventoryStockBatch`, `Invoice`, `CashDrawerShift`, `Stay`, `SurgeryBooking`) suffer lost updates, negative physical narcotic/surgical stock, double-booked beds, and corrupted invoice balances under concurrent load.

### 2.3 Cascade Role Wipe in Migration & Dangerous `DeleteBehavior.Cascade` (`DB-004` — CRITICAL)
1. **Migration Role Wipe (`20260902085606_AddPhase3To18HospitalEntities.cs:20-29`):** Deletes `AspNetRoles` rows for `Patient` and `Admin` before re-inserting them at line 4267. Because `FK_AspNetUserRoles_AspNetRoles_RoleId` uses `Cascade`, applying this migration to an existing database **cascade-deletes all existing Admin and Patient role assignments**!
2. **HIPAA Audit Log & Financial Cascades:** `PatientRiskAlertConfiguration.cs:52-55` sets `DeleteBehavior.Cascade` on `MedicalRecordAuditLogs -> Patient`; `PaymentConfiguration.cs:38-41` cascades `Appointment -> Payments` and `Patient -> Payments`; `20251227204748_init.cs:375-386` cascades `Clinic/Doctor -> Invoices`; and `Clinics -> Rooms -> Beds` uses full `Cascade`.

---

## 3. Indexes, Shadow Foreign Keys, Soft Delete & Normalization (`DB-005`–`DB-008`)

1. **35+ Unique Indexes Break on Soft Delete (`DB-005` — HIGH):**
   - None of the 35+ `.IsUnique()` indexes on `Auditable` entities include `.HasFilter("[IsDeleted] = 0")` (including `MedicalRecordNumber`, `LicenseNumber`, `Clinic.Name`, `{ClinicId, RoomNumber}`, `{RoomId, BedNumber}`, `PrescriptionNumber`, `AccessionNumber`, `ClaimNumber`, `PoNumber`, and 10 one-to-one sub-entities like `EncounterSoapNote.EncounterId` and `OperativeReport.SurgeryBookingId`). Soft-deleting a row permanently blocks reusing its identifier or recreating a 1-to-1 clinical record!
2. **`Auditable.UpdatedBy` Missing `[NotMapped]` & Shadow FKs (`DB-006` — HIGH, Verified in Startup Logs):**
   - `Auditable.cs:17` omits `[NotMapped]` on `UpdatedBy` (present on `CreatedBy` & `DeletedBy`), creating enforced `FK_<Table>_AspNetUsers_UpdatedById` across 60+ tables (which fails whenever `_currentUserId == "system"`) AND generating duplicate shadow column **`Clinics.UpdatedById1`** (`EF Core Warning 10625` captured in `evidence/logs/api-startup-ef-warnings.log`)!
   - Additional accidental shadow/unconstrained FKs: `Appointments.userId` (`Appointment.cs:28`), `Appointments.InvoiceId` (`Appointment.cs:29`), `Reviews.PatientId` (`Patient.cs:32`), dead unconstrained `Invoices.PaymentId` (`Invoice.cs:12`), and unconstrained `PatientMergeAudit.SourcePatientId`.
   - `EF Core Warning 10622` captured live: `Doctor` and `Appointment` have global soft-delete filters while required dependents `Operation`, `Payment`, and `Review` do not!
3. **Soft Delete, Audit Trail & Plaintext PHI (`DB-007` — HIGH):**
   - `Payment` (`Payment.cs:3`) and `Operation` (`Operation.cs:3`) lack `Auditable` and `IsDeleted` (hard-deletable); `ApplicationRole` has `IsDeleted` with **no query filter**.
   - `ApplicationDbContext.PopulateAuditFields()` (`:207-222`) does not intercept `EntityState.Deleted` and leaves `DeletedById` / `DeletedOn` `null` on soft-deletes.
   - `MedicalRecordAuditLog` inherits `Auditable` (mutable/soft-deletable, violating `SECURITY_RULES.md` §4 `Append-Only`), lacks `UserRole`/`UserName` columns, and 95% of clinical endpoints never write to it. Over **40 sensitive PHI columns** remain unencrypted in SQL.
4. **Migration Hygiene, Precision & Seed Defects (`DB-008` — MEDIUM):**
   - `20260718171009_AddDefaultPatientUser.cs:40-55` `Down()` deletes `AspNetUsers` **before** updating `Patients.UserId` (guaranteed FK rollback failure); `20260528072149_UpdateDatabaseModel.cs` is an empty no-op migration; `20260902085606` was manually edited (`git diff` shows 190 changed lines); `CashDrawerShift` lacks `.HasPrecision(18,2)` on all 5 decimal columns (`QueueToken.cs:44-50`); and `ServiceTypeConfiguration.cs:20-41` seeds HVAC services (`Installation`, `Maintenance`, `Emergency Repair`).
