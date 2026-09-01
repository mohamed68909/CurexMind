using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record SoapNoteDto(
        string Subjective,
        string Objective,
        string Assessment,
        string Plan
    );

    public record CreateClinicalEncounterRequest(
        Guid PatientId,
        Guid DoctorId,
        Guid ClinicId,
        Guid? AppointmentId = null,
        string ChiefComplaint = "",
        string? HistoryOfPresentIllness = null,
        string? PhysicalExamination = null,
        string? DiagnosisNotes = null,
        string? PrimaryDiagnosisCode = null,
        string? PrimaryDiagnosisName = null,
        SoapNoteDto? SoapNote = null,
        DateTime? FollowUpDate = null,
        string? FollowUpInstructions = null
    );

    public record UpdateClinicalEncounterRequest(
        string ChiefComplaint,
        string? HistoryOfPresentIllness = null,
        string? PhysicalExamination = null,
        string? DiagnosisNotes = null,
        string? PrimaryDiagnosisCode = null,
        string? PrimaryDiagnosisName = null,
        SoapNoteDto? SoapNote = null,
        DateTime? FollowUpDate = null,
        string? FollowUpInstructions = null
    );

    public record SignOffEncounterRequest(
        string? FinalNotes = null
    );

    public record CreateEncounterAddendumRequest(
        string Note
    );

    public record EncounterAddendumResponse(
        Guid Id,
        Guid EncounterId,
        string DoctorId,
        string? DoctorName,
        string Note,
        DateTime AddedAt
    );

    public record ClinicalEncounterResponse(
        Guid Id,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid DoctorId,
        string DoctorName,
        Guid ClinicId,
        string ClinicName,
        Guid? AppointmentId,
        DateTime EncounterDate,
        EncounterStatus Status,
        string ChiefComplaint,
        string? HistoryOfPresentIllness,
        string? PhysicalExamination,
        string? DiagnosisNotes,
        string? PrimaryDiagnosisCode,
        string? PrimaryDiagnosisName,
        SoapNoteDto? SoapNote,
        DateTime? FollowUpDate,
        string? FollowUpInstructions,
        bool IsSignedOff,
        DateTime? SignedOffAt,
        string? SignedOffByDoctorName,
        IReadOnlyList<EncounterAddendumResponse> Addendums,
        IReadOnlyList<PrescriptionResponse> Prescriptions,
        IReadOnlyList<DiagnosticOrderResponse> DiagnosticOrders
    );

    public record EncounterTimelineItemResponse(
        Guid EncounterId,
        DateTime EncounterDate,
        string DoctorName,
        string ClinicName,
        string ChiefComplaint,
        string? PrimaryDiagnosisCode,
        string? PrimaryDiagnosisName,
        bool IsSignedOff,
        int PrescriptionCount,
        int DiagnosticOrderCount
    );
}
