using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Emergency
{
    public record CreateStatOrderRequest(
        EmergencyStatOrderType OrderType,
        string Description,
        bool IsStat = true
    );

    public record ExecuteStatOrderRequest(
        string? ExecutionNotes
    );

    public record EmergencyStatOrderResponse(
        Guid Id,
        Guid EmergencyVisitId,
        string? DoctorName,
        EmergencyStatOrderType OrderType,
        string Description,
        DateTime OrderedAt,
        bool IsStat,
        bool IsExecuted,
        string? ExecutedByNurseName,
        DateTime? ExecutedAt,
        string? ExecutionNotes
    );

    public record ActivateEmergencyCodeRequest(
        EmergencyCodeType CodeType,
        Guid? ResuscitationLeaderDoctorId,
        int CprCyclesCount,
        int DefibrillationShocksCount,
        int EpinephrineDosesCount,
        bool AchievedRosc,
        DateTime? RoscTime,
        string? OutcomeNotes
    );

    public record EmergencyCodeActivationResponse(
        Guid Id,
        Guid EmergencyVisitId,
        EmergencyCodeType CodeType,
        DateTime ActivatedAt,
        string? ActivatedByName,
        string? ResuscitationLeaderDoctorName,
        int CprCyclesCount,
        int DefibrillationShocksCount,
        int EpinephrineDosesCount,
        bool AchievedRosc,
        DateTime? RoscTime,
        string? OutcomeNotes
    );

    public record ExecuteDispositionRequest(
        EmergencyDispositionType DispositionType,
        string? AssignedInpatientWardBed,
        string? DispositionNotes
    );

    public record EmergencyTrackingBoardFilterRequest(
        EmergencyBayType? BayType = null,
        EmergencyVisitStatus? Status = null,
        EsiTriageLevel? EsiLevel = null
    );

    public record EmergencyPrintableSummaryResponse(
        Guid VisitId,
        string EmergencyAccessionNumber,
        string PatientName,
        string MedicalRecordNumber,
        string Gender,
        int Age,
        string ChiefComplaint,
        string ArrivalMode,
        DateTime ArrivalTime,
        string? AssignedBayName,
        string? AttendingDoctorName,
        EsiTriageLevel? EsiLevel,
        IReadOnlyList<EmergencyTriageAssessmentResponse> TriageAssessments,
        IReadOnlyList<EmergencyStatOrderResponse> StatOrders,
        IReadOnlyList<EmergencyCodeActivationResponse> CodeActivations,
        EmergencyDispositionType? DispositionType,
        DateTime? DispositionTime,
        string? DispositionNotes,
        string PrintableHtmlSummary
    );
}
