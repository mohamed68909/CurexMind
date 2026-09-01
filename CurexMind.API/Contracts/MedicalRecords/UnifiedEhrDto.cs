using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Contracts.Patient.Responses;
using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.MedicalRecords
{
    public record UnifiedEhrResponse(
        // Patient Demographics & Profile
        Guid PatientId,
        string MedicalRecordNumber,
        string FullName,
        string PhoneNumber,
        string? Email,
        Gender Gender,
        DateTime DateOfBirth,
        int Age,
        BloodType BloodType,
        string? NationalId,
        string? PassportNumber,
        string? Address,
        string? City,
        string? Governorate,
        string? EmergencyContactName,
        string? EmergencyContactPhone,

        // Clinical Safety & Risk Banners
        IReadOnlyList<PatientRiskAlertResponse> ActiveRiskAlerts,
        IReadOnlyList<PatientAllergyResponse> Allergies,
        IReadOnlyList<PatientConditionResponse> ChronicConditions,

        // Clinical Activity History
        IReadOnlyList<ClinicalEncounterResponse> RecentEncounters,
        IReadOnlyList<PrescriptionResponse> RecentPrescriptions,
        IReadOnlyList<DiagnosticOrderResponse> RecentDiagnosticOrders,
        IReadOnlyList<VitalSignsResponse> RecentVitalSigns,
        IReadOnlyList<PatientDocumentResponse> Documents,

        // High-level Statistical Summary
        EhrSummaryMetrics Metrics
    );

    public record EhrSummaryMetrics(
        int TotalEncounters,
        int TotalPrescriptions,
        int TotalLabRadiologyOrders,
        int TotalRecordedVitals,
        int TotalUploadedDocuments,
        decimal TotalOutstandingBalance
    );
}
