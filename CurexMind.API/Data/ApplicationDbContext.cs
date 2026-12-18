using CurexMind.API.Entities;
using CurexMind.API.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;

namespace CurexMind.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Doctor>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Stay>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Appointment>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Invoice>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Clinic>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Room>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<EmergencyContact>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientAllergy>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientCondition>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<VitalSigns>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientDocument>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 3 Entities
            modelBuilder.Entity<DoctorSchedule>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<DoctorLeave>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientQueueEntry>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ClinicalEncounter>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<EncounterSoapNote>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<EncounterAddendum>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Prescription>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PrescriptionItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<DiagnosticOrder>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<DiagnosticOrderItem>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 4 Entities
            modelBuilder.Entity<QueueToken>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<CashDrawerShift>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 5 Entities
            modelBuilder.Entity<PatientRiskAlert>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<MedicalRecordAuditLog>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 6 Entities
            modelBuilder.Entity<Bed>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<InpatientRoundNote>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<InpatientMarItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<BedTransferLog>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<DischargeSummary>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 7 Entities
            modelBuilder.Entity<SurgeryBooking>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PreOpEvaluation>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<SurgicalSafetyChecklist>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<IntraOpLog>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PacuRecord>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<OperativeReport>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<SurgicalConsumableItem>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 8 Entities
            modelBuilder.Entity<LabSpecimen>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<LabTestParameterResult>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<LabVerificationReport>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 9 Entities
            modelBuilder.Entity<RadiologyStudy>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<RadiologyReport>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<RadiologyReportAddendum>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<RadiologyCriticalAlert>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 10 Entities
            modelBuilder.Entity<MedicationCatalogItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<MedicationInventoryBatch>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PrescriptionDispenseOrder>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PrescriptionDispenseItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ControlledSubstanceLog>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 11 Entities
            modelBuilder.Entity<EmergencyVisit>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<EmergencyTriageAssessment>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<EmergencyStatOrder>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<EmergencyCodeActivation>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 12 Entities
            modelBuilder.Entity<InsuranceCompany>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<InsurancePlan>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientInsurancePolicy>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<BillingChargeItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<MedicalClaim>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<MedicalClaimItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientReceipt>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 13 Entities
            modelBuilder.Entity<ClinicalProblem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientCdssAlert>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ChronicCarePlan>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ClinicalHandoverSbar>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 14 Entities
            modelBuilder.Entity<InventoryWarehouse>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<InventoryItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<InventoryStockBatch>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<StockMovementLedger>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PurchaseOrder>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PurchaseOrderItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<CssdSterilizationCycle>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<BiomedicalAsset>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<BiomedicalMaintenanceLog>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 15 Entities
            modelBuilder.Entity<PatientSafetyIncident>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<IncidentRootCauseAnalysis>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<CorrectivePreventiveAction>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<HaiSurveillanceRecord>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<AspDrugPreAuth>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<QualityAuditRecord>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 16 Entities
            modelBuilder.Entity<TelemedicineSession>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<RpmTelemetryReading>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 17 Entities
            modelBuilder.Entity<PatientDuplicateMatch>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientMergeAudit>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PatientProxyAccess>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PortalSecureMessage>().HasQueryFilter(x => !x.IsDeleted);

            // Phase 18 Entities
            modelBuilder.Entity<ClinicalTrialProtocol>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<TrialStudyArm>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<TrialSubjectEnrollment>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<TrialAdverseEvent>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<BioSpecimenSample>().HasQueryFilter(x => !x.IsDeleted);

            // Clinical Order Sets & Protocols
            modelBuilder.Entity<ClinicalOrderSet>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ClinicalOrderSetItem>().HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public override int SaveChanges()
        {
            PopulateAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            PopulateAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void PopulateAuditFields()
        {
            var httpContext = _httpContextAccessor?.HttpContext;
            var userId = httpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var correlationId = httpContext?.Items["X-Correlation-ID"]?.ToString()
                ?? httpContext?.Response?.Headers["X-Correlation-ID"].FirstOrDefault();

            // HIPAA Immutability Enforcement for MedicalRecordAuditLog
            foreach (var auditEntry in ChangeTracker.Entries<MedicalRecordAuditLog>())
            {
                if (auditEntry.State == EntityState.Modified || auditEntry.State == EntityState.Deleted)
                {
                    throw new InvalidOperationException("HIPAA Audit Trail Violation: MedicalRecordAuditLog records are strictly immutable and cannot be updated or deleted.");
                }

                if (auditEntry.State == EntityState.Added)
                {
                    if (string.IsNullOrWhiteSpace(auditEntry.Entity.CorrelationId))
                    {
                        auditEntry.Entity.CorrelationId = correlationId;
                    }

                    if (string.IsNullOrWhiteSpace(auditEntry.Entity.IpAddress))
                    {
                        auditEntry.Entity.IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString();
                    }

                    if (string.IsNullOrWhiteSpace(auditEntry.Entity.UserAgent))
                    {
                        auditEntry.Entity.UserAgent = httpContext?.Request?.Headers["User-Agent"].FirstOrDefault();
                    }

                    if (string.IsNullOrWhiteSpace(auditEntry.Entity.AccessedByUserId) && !string.IsNullOrWhiteSpace(userId))
                    {
                        auditEntry.Entity.AccessedByUserId = userId;
                    }
                }
            }

            foreach (var entry in ChangeTracker.Entries<Auditable>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOn = DateTime.UtcNow;
                    entry.Entity.CreatedById = userId ?? "System";
                    entry.Entity.UpdatedOn = DateTime.UtcNow;
                    entry.Entity.UpdatedById = userId;
                    entry.Entity.IsDeleted = false;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedOn = DateTime.UtcNow;
                    entry.Entity.UpdatedById = userId;
                }
            }
        }

        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Operation> Operations => Set<Operation>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<Stay> Stays => Set<Stay>();
        public DbSet<Clinic> Clinics => Set<Clinic>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();
        public DbSet<PatientAllergy> PatientAllergies => Set<PatientAllergy>();
        public DbSet<PatientCondition> PatientConditions => Set<PatientCondition>();
        public DbSet<VitalSigns> VitalSignsRecords => Set<VitalSigns>();
        public DbSet<PatientDocument> PatientDocuments => Set<PatientDocument>();

        // Phase 3 DbSets
        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
        public DbSet<DoctorLeave> DoctorLeaves => Set<DoctorLeave>();
        public DbSet<PatientQueueEntry> PatientQueueEntries => Set<PatientQueueEntry>();
        public DbSet<ClinicalEncounter> ClinicalEncounters => Set<ClinicalEncounter>();
        public DbSet<EncounterSoapNote> EncounterSoapNotes => Set<EncounterSoapNote>();
        public DbSet<EncounterAddendum> EncounterAddendums => Set<EncounterAddendum>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
        public DbSet<DiagnosticOrder> DiagnosticOrders => Set<DiagnosticOrder>();
        public DbSet<DiagnosticOrderItem> DiagnosticOrderItems => Set<DiagnosticOrderItem>();

        // Phase 4 DbSets
        public DbSet<QueueToken> QueueTokens => Set<QueueToken>();
        public DbSet<CashDrawerShift> CashDrawerShifts => Set<CashDrawerShift>();

        // Phase 5 DbSets
        public DbSet<PatientRiskAlert> PatientRiskAlerts => Set<PatientRiskAlert>();
        public DbSet<MedicalRecordAuditLog> MedicalRecordAuditLogs => Set<MedicalRecordAuditLog>();

        // Phase 6 DbSets
        public DbSet<Bed> Beds => Set<Bed>();
        public DbSet<InpatientRoundNote> InpatientRoundNotes => Set<InpatientRoundNote>();
        public DbSet<InpatientMarItem> InpatientMarItems => Set<InpatientMarItem>();
        public DbSet<BedTransferLog> BedTransferLogs => Set<BedTransferLog>();
        public DbSet<DischargeSummary> DischargeSummaries => Set<DischargeSummary>();

        // Phase 7 DbSets
        public DbSet<SurgeryBooking> SurgeryBookings => Set<SurgeryBooking>();
        public DbSet<PreOpEvaluation> PreOpEvaluations => Set<PreOpEvaluation>();
        public DbSet<SurgicalSafetyChecklist> SurgicalSafetyChecklists => Set<SurgicalSafetyChecklist>();
        public DbSet<IntraOpLog> IntraOpLogs => Set<IntraOpLog>();
        public DbSet<PacuRecord> PacuRecords => Set<PacuRecord>();
        public DbSet<OperativeReport> OperativeReports => Set<OperativeReport>();
        public DbSet<SurgicalConsumableItem> SurgicalConsumableItems => Set<SurgicalConsumableItem>();

        // Phase 8 DbSets
        public DbSet<LabSpecimen> LabSpecimens => Set<LabSpecimen>();
        public DbSet<LabTestParameterResult> LabTestParameterResults => Set<LabTestParameterResult>();
        public DbSet<LabVerificationReport> LabVerificationReports => Set<LabVerificationReport>();

        // Phase 9 DbSets
        public DbSet<RadiologyStudy> RadiologyStudies => Set<RadiologyStudy>();
        public DbSet<RadiologyReport> RadiologyReports => Set<RadiologyReport>();
        public DbSet<RadiologyReportAddendum> RadiologyReportAddenda => Set<RadiologyReportAddendum>();
        public DbSet<RadiologyCriticalAlert> RadiologyCriticalAlerts => Set<RadiologyCriticalAlert>();

        // Phase 10 DbSets
        public DbSet<MedicationCatalogItem> MedicationCatalogItems => Set<MedicationCatalogItem>();
        public DbSet<MedicationInventoryBatch> MedicationInventoryBatches => Set<MedicationInventoryBatch>();
        public DbSet<PrescriptionDispenseOrder> PrescriptionDispenseOrders => Set<PrescriptionDispenseOrder>();
        public DbSet<PrescriptionDispenseItem> PrescriptionDispenseItems => Set<PrescriptionDispenseItem>();
        public DbSet<ControlledSubstanceLog> ControlledSubstanceLogs => Set<ControlledSubstanceLog>();

        // Phase 11 DbSets
        public DbSet<EmergencyVisit> EmergencyVisits => Set<EmergencyVisit>();
        public DbSet<EmergencyTriageAssessment> EmergencyTriageAssessments => Set<EmergencyTriageAssessment>();
        public DbSet<EmergencyStatOrder> EmergencyStatOrders => Set<EmergencyStatOrder>();
        public DbSet<EmergencyCodeActivation> EmergencyCodeActivations => Set<EmergencyCodeActivation>();

        // Phase 12 DbSets
        public DbSet<InsuranceCompany> InsuranceCompanies => Set<InsuranceCompany>();
        public DbSet<InsurancePlan> InsurancePlans => Set<InsurancePlan>();
        public DbSet<PatientInsurancePolicy> PatientInsurancePolicies => Set<PatientInsurancePolicy>();
        public DbSet<BillingChargeItem> BillingChargeItems => Set<BillingChargeItem>();
        public DbSet<MedicalClaim> MedicalClaims => Set<MedicalClaim>();
        public DbSet<MedicalClaimItem> MedicalClaimItems => Set<MedicalClaimItem>();
        public DbSet<PatientReceipt> PatientReceipts => Set<PatientReceipt>();

        // Phase 13 DbSets
        public DbSet<ClinicalProblem> ClinicalProblems => Set<ClinicalProblem>();
        public DbSet<PatientCdssAlert> PatientCdssAlerts => Set<PatientCdssAlert>();
        public DbSet<ChronicCarePlan> ChronicCarePlans => Set<ChronicCarePlan>();
        public DbSet<ClinicalHandoverSbar> ClinicalHandoverSbars => Set<ClinicalHandoverSbar>();

        // Phase 14 DbSets
        public DbSet<InventoryWarehouse> InventoryWarehouses => Set<InventoryWarehouse>();
        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
        public DbSet<InventoryStockBatch> InventoryStockBatches => Set<InventoryStockBatch>();
        public DbSet<StockMovementLedger> StockMovementLedgers => Set<StockMovementLedger>();
        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
        public DbSet<CssdSterilizationCycle> CssdSterilizationCycles => Set<CssdSterilizationCycle>();
        public DbSet<BiomedicalAsset> BiomedicalAssets => Set<BiomedicalAsset>();
        public DbSet<BiomedicalMaintenanceLog> BiomedicalMaintenanceLogs => Set<BiomedicalMaintenanceLog>();

        // Phase 15 DbSets
        public DbSet<PatientSafetyIncident> PatientSafetyIncidents => Set<PatientSafetyIncident>();
        public DbSet<IncidentRootCauseAnalysis> IncidentRootCauseAnalyses => Set<IncidentRootCauseAnalysis>();
        public DbSet<CorrectivePreventiveAction> CorrectivePreventiveActions => Set<CorrectivePreventiveAction>();
        public DbSet<HaiSurveillanceRecord> HaiSurveillanceRecords => Set<HaiSurveillanceRecord>();
        public DbSet<AspDrugPreAuth> AspDrugPreAuths => Set<AspDrugPreAuth>();
        public DbSet<QualityAuditRecord> QualityAuditRecords => Set<QualityAuditRecord>();

        // Phase 16 DbSets
        public DbSet<TelemedicineSession> TelemedicineSessions => Set<TelemedicineSession>();
        public DbSet<RpmTelemetryReading> RpmTelemetryReadings => Set<RpmTelemetryReading>();

        // Phase 17 DbSets
        public DbSet<PatientDuplicateMatch> PatientDuplicateMatches => Set<PatientDuplicateMatch>();
        public DbSet<PatientMergeAudit> PatientMergeAudits => Set<PatientMergeAudit>();
        public DbSet<PatientProxyAccess> PatientProxyAccesses => Set<PatientProxyAccess>();
        public DbSet<PortalSecureMessage> PortalSecureMessages => Set<PortalSecureMessage>();

        // Phase 18 DbSets
        public DbSet<ClinicalTrialProtocol> ClinicalTrialProtocols => Set<ClinicalTrialProtocol>();
        public DbSet<TrialStudyArm> TrialStudyArms => Set<TrialStudyArm>();
        public DbSet<TrialSubjectEnrollment> TrialSubjectEnrollments => Set<TrialSubjectEnrollment>();
        public DbSet<TrialAdverseEvent> TrialAdverseEvents => Set<TrialAdverseEvent>();
        public DbSet<BioSpecimenSample> BioSpecimenSamples => Set<BioSpecimenSample>();

        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();

        // Clinical Order Sets & Protocols
        public DbSet<ClinicalOrderSet> ClinicalOrderSets => Set<ClinicalOrderSet>();
        public DbSet<ClinicalOrderSetItem> ClinicalOrderSetItems => Set<ClinicalOrderSetItem>();
    }
}
