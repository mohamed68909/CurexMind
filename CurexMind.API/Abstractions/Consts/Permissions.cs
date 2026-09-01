namespace CurexMind.API.Abstractions.Consts
{
    public static class Permissions
    {
        public static class Patients
        {
            public const string View = "Patients.View";
            public const string Create = "Patients.Create";
            public const string Update = "Patients.Update";
            public const string Delete = "Patients.Delete";
            public const string ViewMedicalHistory = "Patients.ViewMedicalHistory";
            public const string ManageMedicalHistory = "Patients.ManageMedicalHistory";
            public const string RecordVitals = "Patients.RecordVitals";
            public const string ManageDocuments = "Patients.ManageDocuments";
        }

        public static class Appointments
        {
            public const string View = "Appointments.View";
            public const string Create = "Appointments.Create";
            public const string Update = "Appointments.Update";
            public const string Cancel = "Appointments.Cancel";
        }

        public static class MedicalRecords
        {
            public const string View = "MedicalRecords.View";
            public const string Create = "MedicalRecords.Create";
            public const string Update = "MedicalRecords.Update";
            public const string Export = "MedicalRecords.Export";
            public const string AuditLogs = "MedicalRecords.AuditLogs";
            public const string RiskAlerts = "MedicalRecords.RiskAlerts";
        }

        public static class Encounters
        {
            public const string View = "Encounters.View";
            public const string Create = "Encounters.Create";
            public const string Update = "Encounters.Update";
            public const string SignOff = "Encounters.SignOff";
            public const string Addendum = "Encounters.Addendum";
        }

        public static class Prescriptions
        {
            public const string View = "Prescriptions.View";
            public const string Create = "Prescriptions.Create";
            public const string Update = "Prescriptions.Update";
            public const string Cancel = "Prescriptions.Cancel";
        }

        public static class DiagnosticOrders
        {
            public const string View = "DiagnosticOrders.View";
            public const string Create = "DiagnosticOrders.Create";
            public const string Update = "DiagnosticOrders.Update";
            public const string Cancel = "DiagnosticOrders.Cancel";
        }

        public static class DoctorQueue
        {
            public const string View = "DoctorQueue.View";
            public const string Manage = "DoctorQueue.Manage";
        }

        public static class DoctorSchedule
        {
            public const string View = "DoctorSchedule.View";
            public const string Manage = "DoctorSchedule.Manage";
        }

        public static class Invoices
        {
            public const string View = "Invoices.View";
            public const string Create = "Invoices.Create";
            public const string Update = "Invoices.Update";
        }

        public static class Reports
        {
            public const string View = "Reports.View";
            public const string Export = "Reports.Export";
        }

        public static class Users
        {
            public const string Manage = "Users.Manage";
        }

        public static class Clinics
        {
            public const string View = "Clinics.View";
            public const string Manage = "Clinics.Manage";
        }

        public static class Staff
        {
            public const string View = "Staff.View";
            public const string Manage = "Staff.Manage";
        }

        public static class Doctors
        {
            public const string View = "Doctors.View";
            public const string Manage = "Doctors.Manage";
        }

        public static class Rooms
        {
            public const string View = "Rooms.View";
            public const string Manage = "Rooms.Manage";
        }

        public static class Reception
        {
            public const string View = "Reception.View";
            public const string RegisterWalkIn = "Reception.RegisterWalkIn";
            public const string CheckIn = "Reception.CheckIn";
            public const string CollectPayment = "Reception.CollectPayment";
            public const string ManageShifts = "Reception.ManageShifts";
            public const string Dashboard = "Reception.Dashboard";
        }

        public static class Inpatient
        {
            public const string View = "Inpatient.View";
            public const string Admit = "Inpatient.Admit";
            public const string CareRounds = "Inpatient.CareRounds";
            public const string MAR = "Inpatient.MAR";
            public const string Transfer = "Inpatient.Transfer";
            public const string Housekeeping = "Inpatient.Housekeeping";
            public const string Discharge = "Inpatient.Discharge";
        }

        public static class Surgery
        {
            public const string View = "Surgery.View";
            public const string Book = "Surgery.Book";
            public const string PreOp = "Surgery.PreOp";
            public const string SafetyChecklist = "Surgery.SafetyChecklist";
            public const string IntraOp = "Surgery.IntraOp";
            public const string PACU = "Surgery.PACU";
            public const string OperativeReport = "Surgery.OperativeReport";
            public const string Consumables = "Surgery.Consumables";
        }

        public static class Laboratory
        {
            public const string View = "Laboratory.View";
            public const string CollectSpecimen = "Laboratory.CollectSpecimen";
            public const string ReceiveSpecimen = "Laboratory.ReceiveSpecimen";
            public const string EnterResults = "Laboratory.EnterResults";
            public const string Verify = "Laboratory.Verify";
            public const string AcknowledgePanic = "Laboratory.AcknowledgePanic";
            public const string PrintReport = "Laboratory.PrintReport";
        }

        public static class Radiology
        {
            public const string View = "Radiology.View";
            public const string ScheduleStudy = "Radiology.ScheduleStudy";
            public const string AcquireStudy = "Radiology.AcquireStudy";
            public const string Report = "Radiology.Report";
            public const string Addendum = "Radiology.Addendum";
            public const string AcknowledgeCritical = "Radiology.AcknowledgeCritical";
            public const string PrintReport = "Radiology.PrintReport";
        }

        public static class Pharmacy
        {
            public const string View = "Pharmacy.View";
            public const string ManageCatalog = "Pharmacy.ManageCatalog";
            public const string ManageInventory = "Pharmacy.ManageInventory";
            public const string Dispense = "Pharmacy.Dispense";
            public const string VerifyPrescription = "Pharmacy.VerifyPrescription";
            public const string ControlledSubstances = "Pharmacy.ControlledSubstances";
            public const string PrintLabels = "Pharmacy.PrintLabels";
        }

        public static class Emergency
        {
            public const string View = "Emergency.View";
            public const string Register = "Emergency.Register";
            public const string Triage = "Emergency.Triage";
            public const string OrderStat = "Emergency.OrderStat";
            public const string ExecuteStat = "Emergency.ExecuteStat";
            public const string CodeTeam = "Emergency.CodeTeam";
            public const string Disposition = "Emergency.Disposition";
            public const string PrintSummary = "Emergency.PrintSummary";
        }

        public static class Billing
        {
            public const string View = "Billing.View";
            public const string ManageInsurance = "Billing.ManageInsurance";
            public const string CaptureCharges = "Billing.CaptureCharges";
            public const string GenerateClaims = "Billing.GenerateClaims";
            public const string AdjudicateClaims = "Billing.AdjudicateClaims";
            public const string ProcessPayments = "Billing.ProcessPayments";
            public const string PrintTaxInvoice = "Billing.PrintTaxInvoice";
        }

        public static class Emr
        {
            public const string ViewTimeline = "Emr.ViewTimeline";
            public const string ManageProblems = "Emr.ManageProblems";
            public const string CdssEvaluate = "Emr.CdssEvaluate";
            public const string CdssAcknowledge = "Emr.CdssAcknowledge";
            public const string ManageCarePlans = "Emr.ManageCarePlans";
            public const string HandoverSbar = "Emr.HandoverSbar";
            public const string ExportDossier = "Emr.ExportDossier";
        }

        public static class Inventory
        {
            public const string View = "Inventory.View";
            public const string ManageWarehouses = "Inventory.ManageWarehouses";
            public const string ManageItems = "Inventory.ManageItems";
            public const string ReceiveStock = "Inventory.ReceiveStock";
            public const string ManagePurchaseOrders = "Inventory.ManagePurchaseOrders";
            public const string ApprovePurchaseOrders = "Inventory.ApprovePurchaseOrders";
            public const string LogConsumption = "Inventory.LogConsumption";
            public const string ManageCssd = "Inventory.ManageCssd";
            public const string ManageBiomedical = "Inventory.ManageBiomedical";
        }

        public static class Quality
        {
            public const string View = "Quality.View";
            public const string ReportIncident = "Quality.ReportIncident";
            public const string ManageRcaCapa = "Quality.ManageRcaCapa";
            public const string ManageHai = "Quality.ManageHai";
            public const string ManageAsp = "Quality.ManageAsp";
            public const string PerformAudit = "Quality.PerformAudit";
        }

        public static class Telemedicine
        {
            public const string View = "Telemedicine.View";
            public const string ScheduleSession = "Telemedicine.ScheduleSession";
            public const string JoinRoom = "Telemedicine.JoinRoom";
            public const string ManageRpm = "Telemedicine.ManageRpm";
            public const string AcknowledgeAlerts = "Telemedicine.AcknowledgeAlerts";
        }

        public static class Empi
        {
            public const string View = "Empi.View";
            public const string ManageDuplicates = "Empi.ManageDuplicates";
            public const string MergePatient = "Empi.MergePatient";
            public const string UnmergePatient = "Empi.UnmergePatient";
        }

        public static class Portal
        {
            public const string View = "Portal.View";
            public const string ManageProxy = "Portal.ManageProxy";
            public const string SendMessages = "Portal.SendMessages";
        }

        public static class ClinicalTrials
        {
            public const string View = "ClinicalTrials.View";
            public const string ManageProtocols = "ClinicalTrials.ManageProtocols";
            public const string EnrollSubjects = "ClinicalTrials.EnrollSubjects";
            public const string ReportSafetyEvents = "ClinicalTrials.ReportSafetyEvents";
            public const string ManageBiobank = "ClinicalTrials.ManageBiobank";
        }

        public static readonly IReadOnlyList<string> All =
        [
            Patients.View, Patients.Create, Patients.Update, Patients.Delete,
            Patients.ViewMedicalHistory, Patients.ManageMedicalHistory, Patients.RecordVitals, Patients.ManageDocuments,
            Appointments.View, Appointments.Create, Appointments.Update, Appointments.Cancel,
            MedicalRecords.View, MedicalRecords.Create, MedicalRecords.Update, MedicalRecords.Export, MedicalRecords.AuditLogs, MedicalRecords.RiskAlerts,
            Encounters.View, Encounters.Create, Encounters.Update, Encounters.SignOff, Encounters.Addendum,
            Prescriptions.View, Prescriptions.Create, Prescriptions.Update, Prescriptions.Cancel,
            DiagnosticOrders.View, DiagnosticOrders.Create, DiagnosticOrders.Update, DiagnosticOrders.Cancel,
            DoctorQueue.View, DoctorQueue.Manage,
            DoctorSchedule.View, DoctorSchedule.Manage,
            Reception.View, Reception.RegisterWalkIn, Reception.CheckIn, Reception.CollectPayment, Reception.ManageShifts, Reception.Dashboard,
            Inpatient.View, Inpatient.Admit, Inpatient.CareRounds, Inpatient.MAR, Inpatient.Transfer, Inpatient.Housekeeping, Inpatient.Discharge,
            Surgery.View, Surgery.Book, Surgery.PreOp, Surgery.SafetyChecklist, Surgery.IntraOp, Surgery.PACU, Surgery.OperativeReport, Surgery.Consumables,
            Laboratory.View, Laboratory.CollectSpecimen, Laboratory.ReceiveSpecimen, Laboratory.EnterResults, Laboratory.Verify, Laboratory.AcknowledgePanic, Laboratory.PrintReport,
            Radiology.View, Radiology.ScheduleStudy, Radiology.AcquireStudy, Radiology.Report, Radiology.Addendum, Radiology.AcknowledgeCritical, Radiology.PrintReport,
            Pharmacy.View, Pharmacy.ManageCatalog, Pharmacy.ManageInventory, Pharmacy.Dispense, Pharmacy.VerifyPrescription, Pharmacy.ControlledSubstances, Pharmacy.PrintLabels,
            Emergency.View, Emergency.Register, Emergency.Triage, Emergency.OrderStat, Emergency.ExecuteStat, Emergency.CodeTeam, Emergency.Disposition, Emergency.PrintSummary,
            Billing.View, Billing.ManageInsurance, Billing.CaptureCharges, Billing.GenerateClaims, Billing.AdjudicateClaims, Billing.ProcessPayments, Billing.PrintTaxInvoice,
            Emr.ViewTimeline, Emr.ManageProblems, Emr.CdssEvaluate, Emr.CdssAcknowledge, Emr.ManageCarePlans, Emr.HandoverSbar, Emr.ExportDossier,
            Inventory.View, Inventory.ManageWarehouses, Inventory.ManageItems, Inventory.ReceiveStock, Inventory.ManagePurchaseOrders, Inventory.ApprovePurchaseOrders, Inventory.LogConsumption, Inventory.ManageCssd, Inventory.ManageBiomedical,
            Quality.View, Quality.ReportIncident, Quality.ManageRcaCapa, Quality.ManageHai, Quality.ManageAsp, Quality.PerformAudit,
            Telemedicine.View, Telemedicine.ScheduleSession, Telemedicine.JoinRoom, Telemedicine.ManageRpm, Telemedicine.AcknowledgeAlerts,
            Empi.View, Empi.ManageDuplicates, Empi.MergePatient, Empi.UnmergePatient,
            Portal.View, Portal.ManageProxy, Portal.SendMessages,
            ClinicalTrials.View, ClinicalTrials.ManageProtocols, ClinicalTrials.EnrollSubjects, ClinicalTrials.ReportSafetyEvents, ClinicalTrials.ManageBiobank,
            Invoices.View, Invoices.Create, Invoices.Update,
            Reports.View, Reports.Export,
            Users.Manage,
            Clinics.View, Clinics.Manage,
            Staff.View, Staff.Manage,
            Doctors.View, Doctors.Manage,
            Rooms.View, Rooms.Manage
        ];

        public static IReadOnlyList<string> GetPermissionsForRole(string role)
        {
            if (string.Equals(role, DefaultRoles.Admin.Name, StringComparison.OrdinalIgnoreCase))
            {
                return All;
            }

            if (string.Equals(role, DefaultRoles.Manager.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Patients.View, Patients.Create, Patients.Update,
                    Patients.ViewMedicalHistory, Patients.ManageDocuments,
                    Appointments.View, Appointments.Create, Appointments.Update, Appointments.Cancel,
                    MedicalRecords.View, MedicalRecords.Export, MedicalRecords.AuditLogs, MedicalRecords.RiskAlerts,
                    Encounters.View,
                    Prescriptions.View,
                    DiagnosticOrders.View,
                    DoctorQueue.View, DoctorQueue.Manage,
                    DoctorSchedule.View, DoctorSchedule.Manage,
                    Reception.View, Reception.RegisterWalkIn, Reception.CheckIn, Reception.CollectPayment, Reception.ManageShifts, Reception.Dashboard,
                    Inpatient.View, Inpatient.Admit, Inpatient.Transfer, Inpatient.Housekeeping, Inpatient.Discharge,
                    Surgery.View, Surgery.Book, Surgery.OperativeReport, Surgery.Consumables,
                    Laboratory.View, Laboratory.PrintReport,
                    Radiology.View, Radiology.PrintReport,
                    Pharmacy.View, Pharmacy.ManageCatalog, Pharmacy.ManageInventory, Pharmacy.PrintLabels,
                    Emergency.View, Emergency.Register, Emergency.PrintSummary,
                    Billing.View, Billing.ManageInsurance, Billing.CaptureCharges, Billing.GenerateClaims, Billing.AdjudicateClaims, Billing.ProcessPayments, Billing.PrintTaxInvoice,
                    Emr.ViewTimeline, Emr.ExportDossier,
                    Inventory.View, Inventory.ManageWarehouses, Inventory.ManageItems, Inventory.ReceiveStock, Inventory.ManagePurchaseOrders, Inventory.ApprovePurchaseOrders, Inventory.LogConsumption, Inventory.ManageCssd, Inventory.ManageBiomedical,
                    Quality.View, Quality.ReportIncident, Quality.ManageRcaCapa, Quality.ManageHai, Quality.ManageAsp, Quality.PerformAudit,
                    Telemedicine.View, Telemedicine.ScheduleSession, Telemedicine.JoinRoom, Telemedicine.ManageRpm, Telemedicine.AcknowledgeAlerts,
                    Empi.View, Empi.ManageDuplicates, Empi.MergePatient, Empi.UnmergePatient,
                    Portal.View, Portal.ManageProxy, Portal.SendMessages,
                    ClinicalTrials.View, ClinicalTrials.ManageProtocols, ClinicalTrials.EnrollSubjects, ClinicalTrials.ReportSafetyEvents, ClinicalTrials.ManageBiobank,
                    Invoices.View, Invoices.Create, Invoices.Update,
                    Reports.View, Reports.Export,
                    Clinics.View, Clinics.Manage,
                    Staff.View, Staff.Manage,
                    Doctors.View, Doctors.Manage,
                    Rooms.View, Rooms.Manage
                ];
            }

            if (string.Equals(role, DefaultRoles.Doctor.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Patients.View, Patients.ViewMedicalHistory, Patients.ManageMedicalHistory, Patients.RecordVitals, Patients.ManageDocuments,
                    Appointments.View, Appointments.Update,
                    MedicalRecords.View, MedicalRecords.Create, MedicalRecords.Update, MedicalRecords.Export, MedicalRecords.RiskAlerts,
                    Encounters.View, Encounters.Create, Encounters.Update, Encounters.SignOff, Encounters.Addendum,
                    Prescriptions.View, Prescriptions.Create, Prescriptions.Update, Prescriptions.Cancel,
                    DiagnosticOrders.View, DiagnosticOrders.Create, DiagnosticOrders.Update, DiagnosticOrders.Cancel,
                    DoctorQueue.View, DoctorQueue.Manage,
                    DoctorSchedule.View, DoctorSchedule.Manage,
                    Inpatient.View, Inpatient.Admit, Inpatient.CareRounds, Inpatient.MAR, Inpatient.Transfer, Inpatient.Discharge,
                    Surgery.View, Surgery.Book, Surgery.PreOp, Surgery.SafetyChecklist, Surgery.IntraOp, Surgery.PACU, Surgery.OperativeReport, Surgery.Consumables,
                    Laboratory.View, Laboratory.Verify, Laboratory.AcknowledgePanic, Laboratory.PrintReport,
                    Radiology.View, Radiology.ScheduleStudy, Radiology.Report, Radiology.Addendum, Radiology.AcknowledgeCritical, Radiology.PrintReport,
                    Pharmacy.View, Pharmacy.ControlledSubstances, Pharmacy.PrintLabels,
                    Emergency.View, Emergency.Triage, Emergency.OrderStat, Emergency.CodeTeam, Emergency.Disposition, Emergency.PrintSummary,
                    Billing.View, Billing.CaptureCharges,
                    Emr.ViewTimeline, Emr.ManageProblems, Emr.CdssEvaluate, Emr.CdssAcknowledge, Emr.ManageCarePlans, Emr.HandoverSbar, Emr.ExportDossier,
                    Inventory.View, Inventory.LogConsumption,
                    Quality.View, Quality.ReportIncident, Quality.ManageAsp,
                    Telemedicine.View, Telemedicine.ScheduleSession, Telemedicine.JoinRoom, Telemedicine.ManageRpm, Telemedicine.AcknowledgeAlerts,
                    Empi.View,
                    Portal.View, Portal.SendMessages,
                    ClinicalTrials.View, ClinicalTrials.ManageProtocols, ClinicalTrials.EnrollSubjects, ClinicalTrials.ReportSafetyEvents,
                    Reports.View,
                    Clinics.View,
                    Doctors.View,
                    Rooms.View
                ];
            }

            if (string.Equals(role, DefaultRoles.Receptionist.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Patients.View, Patients.Create, Patients.Update,
                    Appointments.View, Appointments.Create, Appointments.Update, Appointments.Cancel,
                    DoctorQueue.View, DoctorQueue.Manage,
                    DoctorSchedule.View,
                    MedicalRecords.View,
                    Reception.View, Reception.RegisterWalkIn, Reception.CheckIn, Reception.CollectPayment, Reception.ManageShifts, Reception.Dashboard,
                    Inpatient.View, Inpatient.Admit,
                    Surgery.View, Surgery.Book,
                    Laboratory.View,
                    Radiology.View, Radiology.ScheduleStudy,
                    Pharmacy.View,
                    Emergency.View, Emergency.Register,
                    Billing.View, Billing.ProcessPayments, Billing.PrintTaxInvoice,
                    Telemedicine.View, Telemedicine.ScheduleSession,
                    Empi.View, Empi.ManageDuplicates,
                    Invoices.View, Invoices.Create,
                    Clinics.View,
                    Doctors.View,
                    Rooms.View
                ];
            }

            if (string.Equals(role, DefaultRoles.Nurse.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Patients.View, Patients.ViewMedicalHistory, Patients.RecordVitals,
                    Appointments.View,
                    Encounters.View,
                    DoctorQueue.View, DoctorQueue.Manage,
                    DoctorSchedule.View,
                    MedicalRecords.View, MedicalRecords.RiskAlerts,
                    Inpatient.View, Inpatient.CareRounds, Inpatient.MAR, Inpatient.Transfer, Inpatient.Housekeeping,
                    Surgery.View, Surgery.SafetyChecklist, Surgery.IntraOp, Surgery.PACU, Surgery.Consumables,
                    Laboratory.View, Laboratory.CollectSpecimen,
                    Radiology.View,
                    Pharmacy.View, Pharmacy.ControlledSubstances,
                    Emergency.View, Emergency.Register, Emergency.Triage, Emergency.ExecuteStat, Emergency.CodeTeam, Emergency.PrintSummary,
                    Emr.ViewTimeline, Emr.CdssEvaluate, Emr.HandoverSbar, Emr.ExportDossier,
                    Inventory.View, Inventory.LogConsumption, Inventory.ManageCssd,
                    Quality.View, Quality.ReportIncident, Quality.ManageHai,
                    Telemedicine.View, Telemedicine.ManageRpm, Telemedicine.AcknowledgeAlerts,
                    Empi.View,
                    Portal.View,
                    ClinicalTrials.View, ClinicalTrials.EnrollSubjects, ClinicalTrials.ReportSafetyEvents,
                    Clinics.View,
                    Rooms.View
                ];
            }

            if (string.Equals(role, DefaultRoles.LabTechnician.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Patients.View, Patients.ViewMedicalHistory, Patients.ManageDocuments,
                    DiagnosticOrders.View, DiagnosticOrders.Update,
                    Laboratory.View, Laboratory.CollectSpecimen, Laboratory.ReceiveSpecimen, Laboratory.EnterResults, Laboratory.Verify, Laboratory.AcknowledgePanic, Laboratory.PrintReport,
                    Radiology.View, Radiology.ScheduleStudy, Radiology.AcquireStudy, Radiology.Report, Radiology.Addendum, Radiology.AcknowledgeCritical, Radiology.PrintReport,
                    ClinicalTrials.View, ClinicalTrials.ManageBiobank,
                    MedicalRecords.View,
                    Clinics.View,
                    Rooms.View
                ];
            }

            if (string.Equals(role, DefaultRoles.Pharmacist.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Patients.View, Patients.ViewMedicalHistory,
                    Prescriptions.View, Prescriptions.Create, Prescriptions.Update,
                    Pharmacy.View, Pharmacy.ManageCatalog, Pharmacy.ManageInventory, Pharmacy.Dispense, Pharmacy.VerifyPrescription, Pharmacy.ControlledSubstances, Pharmacy.PrintLabels,
                    Quality.View, Quality.ManageAsp,
                    Invoices.View, Invoices.Create,
                    Clinics.View
                ];
            }

            if (string.Equals(role, DefaultRoles.Accountant.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Billing.View, Billing.ManageInsurance, Billing.CaptureCharges, Billing.GenerateClaims, Billing.AdjudicateClaims, Billing.ProcessPayments, Billing.PrintTaxInvoice,
                    Inventory.View, Inventory.ManagePurchaseOrders, Inventory.ApprovePurchaseOrders,
                    Invoices.View, Invoices.Create, Invoices.Update,
                    Reports.View, Reports.Export,
                    Clinics.View
                ];
            }

            if (string.Equals(role, DefaultRoles.Patient.Name, StringComparison.OrdinalIgnoreCase))
            {
                return
                [
                    Appointments.View, Appointments.Create,
                    Encounters.View,
                    Prescriptions.View,
                    DiagnosticOrders.View,
                    Telemedicine.View, Telemedicine.JoinRoom, Telemedicine.ManageRpm,
                    Portal.View, Portal.ManageProxy, Portal.SendMessages,
                    Invoices.View,
                    Clinics.View,
                    Doctors.View
                ];
            }

            return Array.Empty<string>();
        }

        public static IReadOnlyList<string> GetPermissionsForRoles(IEnumerable<string> roles)
        {
            var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var role in roles)
            {
                foreach (var perm in GetPermissionsForRole(role))
                {
                    permissions.Add(perm);
                }
            }
            return permissions.ToList();
        }
    }
}
