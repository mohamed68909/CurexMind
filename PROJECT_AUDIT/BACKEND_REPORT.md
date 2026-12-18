# Phase 2 — Backend Architecture & Engineering Audit Report

**Backend Score:** **41 / 100**  
**Audited Scope:** `CurexMind.API` (`Program.cs`, `DI.cs`, 32 Controllers, 35 Services, 29 Error catalogs, 25 Validator files, SignalR Hubs, Helpers, Middlewares)  
**Total Backend Issues:** **14** (`7 Critical`, `5 High`, `1 Medium`, `1 Low`) *(plus cross-referenced `SEC-*`, `DB-*`, and `PERF-*` findings)*

---

## 1. Architecture, Separation of Concerns & SOLID Evaluation

### Strengths Verified
- **Clean Controller Layer:** None of the 32 controllers inject `ApplicationDbContext` directly; all controllers delegate business operations to `I*Service` interfaces registered with appropriate `Scoped` lifetimes in `Extentions/DI.cs:153-189`.
- **Result Pattern Adoption:** Services consistently return `Result` / `Result<T>` rather than throwing exceptions for normal domain control flow.
- **Global Exception Middleware:** `GlobalExceptionHandlerMiddleware.cs` assigns correlation IDs and catches unhandled pipeline exceptions into RFC 7807 `ProblemDetails`.

### Architectural & SOLID Violations (`BE-013`, `BE-014`)
1. **God Services Violating Single Responsibility (`BE-014`):** Six clinical services exceed 30–44 KB each — notably `EmrCdssService.cs` (`44,048 bytes / 867 lines`, mixing timeline aggregation, sepsis/AKI CDSS rules, problem lists, chronic care plans, SBAR handovers, HTML rendering, and DDI screening), `BillingAndRcmService.cs` (`35.7 KB`), `SurgeryService.cs` (`34.1 KB`), `InventoryAndCssdService.cs` (`33.5 KB`), `ReceptionistWorkflowService.cs` (`33.0 KB`), and `EmergencyDepartmentService.cs` (`30.3 KB`).
2. **Divergent Copy-Pasted Drug-Interaction Engines (`BE-014`):** Drug-drug interaction and allergy checks are duplicated inconsistently across `ClinicalEncounterService.cs:313-321`, `PharmacyService.cs:185-221` (5 pairs), and `EmrCdssService.cs:760-827` (15 pairs) — so contraindicated combinations flagged in EMR pass `PharmacyService.CheckInteractionsAsync` silently!
3. **Dual Conflicting Authorization Models (`BE-009`):** Phase 3–18 controllers use policy-based `[HasPermission(Permissions.*)]`, whereas 5 core Phase 1–2 controllers (`InvoiceController`, `AppointmentsController`, `StaysController`, `PaymentsController`, `DashboardController`) hardcode `[Authorize(Roles = "Admin")]` or `[Authorize(Roles = "Admin,Patient")]` — locking `Receptionist`, `Accountant`, `Pharmacist`, and `Manager` out of invoices, appointments, stays, and `/api/Dashboard/receptionist-summary/{userId}`! Meanwhile `UserExtention.HasAccessToPatient` (`:41-45`) omits `Manager`, `Nurse`, `Pharmacist`, `LabTechnician`, and `Accountant`.
4. **Domain Entity Leaked in DTO (`BE-013`):** `AppointmentDetailsResponse.cs:34` exposes the EF Core `[Owned]` entity `UploadedFile? ProfileImageUrl` directly.

---

## 2. Critical SQL Server Crashes & Clinical Business Logic Failures

### 2.1 100% SQL Server Crash in `AppointmentService` (`BE-001` — CRITICAL)
- **Files:** `Extentions/DI.cs:80-83`, `Services/AppointmentService.cs:40-43, 116-119, 388-391`
- `DI.cs` registers `sqlOptions.EnableRetryOnFailure(maxRetryCount: 10, ...)`. In EF Core, `SqlServerRetryingExecutionStrategy` **forbids** calling `_context.Database.BeginTransactionAsync(...)` unless wrapped inside `_context.Database.CreateExecutionStrategy().ExecuteAsync(...)`. `CreateAppointmentAsync`, `UpdateAppointmentAsync`, and `CreateAppointmentPatientAsync` all call `BeginTransactionAsync(IsolationLevel.Serializable)` directly — throwing `InvalidOperationException` (**HTTP 500**) on every appointment creation/update on SQL Server!

### 2.2 Walk-In Patient Registration Crash on SQL Server (`BE-002` — CRITICAL)
- **File:** `Services/ReceptionistWorkflowService.cs:250-265`
- `QuickRegisterWalkInPatientAsync` constructs `new Invoice { ... }` without setting `ServiceTypeId` (`Guid.Empty`), triggering `SqlException: FOREIGN KEY constraint "FK_Invoices_ServiceTypes_ServiceTypeId"` on SQL Server whenever `TargetClinicId` and `TargetDoctorId` are supplied, rolling back the entire registration and returning raw SQL error details (`line 288`).

### 2.3 Pharmacy Narcotics & Dispensing Integrity Failure (`BE-003` — CRITICAL)
- **File:** `Services/PharmacyService.cs:251-393`
- `PharmacyErrors.PrescriptionAlreadyDispensed` and `PatientAllergyContraindicated` are **unused dead code**:
  - `DispensePrescriptionAsync` never checks if `prescription.IsCancelled` or already dispensed, nor whether requested items/quantities match `prescription.Items` — allowing infinite dispensing of arbitrary drugs against any `prescriptionId`.
  - Controlled-substance dual sign-off (`lines 265-269, 299-321`) never checks `request.WitnessUserId != pharmacistUserId` (pharmacist can self-witness Schedule II narcotics!) and accepts any unauthenticated `UserId` (even a `Patient`).

### 2.4 Inventory FEFO Selects Expired Stock First & Negative Billing (`BE-004` — CRITICAL)
- **File:** `Services/InventoryAndCssdService.cs:676-729`
- `LogConsumptionAndBillAsync` orders batches ascending by `b.ExpiryDate` **without filtering `b.ExpiryDate > DateTime.UtcNow`**, preferentially consuming **expired** surgical/medical stock first! Because `InventoryController.cs:266` lacks a validator, passing `Quantity = -100` bypasses `totalAvailable < request.Quantity` and writes a **negative `BillingChargeItem`** crediting the patient's bill.

### 2.5 Unimplemented Clinical Safety Guards Across Surgery, Inpatient, Lab & Radiology (`BE-005` — CRITICAL)
Nine additional domain safety errors are defined in `Errors/*.cs` and **never referenced anywhere**:
- **Surgery (`SurgeryService.cs:273-359, 652`):** Advances surgeries to `InTheater` when `PreOpEvaluation.IsClearedForSurgery == false`, moves patients to `InPACU` when **`SpongesNeedleCountsCorrect == false`** (retained surgical sponge hazard!), and `AddSurgicalConsumableAsync` neither deducts inventory nor bills the patient.
- **Inpatient (`InpatientService.cs:134, 511-580`):** Discharges patients ignoring pending clearances (`ClearancePending` dead code); `UpdateBedHousekeeping` can mark an `Occupied` bed `Available`; if two active stays share a `BedId`, `GetWardBedOccupancyMapAsync` (`activeStays.ToDictionary(s => s.BedId!.Value)`) **crashes with HTTP 500 `ArgumentException` for the entire hospital**.
- **Lab & Radiology (`LaboratoryService.cs:210, 325`, `RadiologyService.cs:190`):** Allows entering results on `Rejected` specimens, overwriting verified pathology reports (`ReportAlreadyVerified` dead code), and signing radiology reports on unacquired `Scheduled` studies (`StudyNotAcquired` dead code).

### 2.6 EMPI Patient Merge Data Loss & Stubbed Unmerge (`BE-006` — CRITICAL)
- **File:** `Services/EmpiAndPortalService.cs:137-266`
- `MergePatientRecordsAsync` migrates only 10 tables and soft-deletes the source patient, **abandoning 18+ clinical tables including `PatientAllergies`** (wiping documented lethal drug allergies!), `PatientConditions`, `LabSpecimens`, `RadiologyStudies`, `EmergencyVisits`, and `MedicalClaims`. `UnmergePatientRecordsAsync` (`lines 246-266`) merely flips `source.IsDeleted = false` without restoring a single record!

---

## 3. Request Validation, Static Files, Identity & Response Consistency

1. **Missing Auto-Validation Pipeline & Infinite-Loop DoS (`BE-007` — CRITICAL):**
   - `DI.cs:26` registers validators in DI without an MVC auto-validation filter; **41+ request endpoints across core and clinical controllers** omit `IValidator<T>`. Critically, `PUT /api/doctor-schedules/{scheduleId}` (`DoctorScheduleController.cs:73`) accepts `SlotDurationMinutes = 0`, causing `while (current.Add(duration) <= schedule.EndTime)` in `DoctorScheduleService.cs:326` to **spin in an infinite CPU/OOM loop**!
2. **Missing `app.UseStaticFiles()` (`BE-008` — HIGH, Verified Live):**
   - `Program.cs` never registers `app.UseStaticFiles()`. Live HTTP probe `GET http://localhost:5252/uploads/doctors/282028ee-c2b1-45a0-9d25-8315195303d7.png` returned **`404 Not Found`** despite the 150 KB file existing in `wwwroot/uploads/doctors/`.
3. **Broken Email Updates (`BE-011` — HIGH):** `PatientService.cs:219` and `DoctorService.cs:281` mutate `user.Email` directly without updating `NormalizedEmail`, breaking `FindByEmailAsync` login.
4. **QuestPDF Defects (`BE-012` — HIGH):** `MedicalPdfReportGenerator.cs:28-55, 106, 193-220` omits `.ThenInclude(p => p!.User)` and `.ThenInclude(d => d!.Clinic)` (printing MRNs instead of patient names), hardcodes `"Status: Active Prescribed"` on cancelled prescriptions, and hardcodes `Fonts.Arial` (unavailable in `mcr.microsoft.com/dotnet/aspnet:9.0` Linux containers).
5. **Status Code & Pagination Inconsistency (`BE-013` — MEDIUM):** `ResultExtention.ToProblem()` uses reflection on Minimal API internals without setting `ObjectResult.StatusCode`; **100+ clinical `Error` constants** omit `statusCode` and return `400 Bad Request` instead of `404`/`409`/`403`; list endpoints mix `{ data: [...] }`, `{ items: [...] }`, `{ stays: [...] }`, and raw `[...]` arrays.
