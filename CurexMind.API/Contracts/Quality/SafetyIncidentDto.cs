using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Quality
{
    public record ReportSafetyIncidentRequest(
        IncidentCategory Category,
        IncidentSeverity Severity,
        string Location,
        Guid? PatientId,
        string Description,
        string ImmediateActionTaken,
        bool IsSentinelEvent
    );

    public record IncidentRcaResponse(
        Guid Id,
        Guid IncidentId,
        string Methodology,
        string PrimaryRootCause,
        string ContributingFactors,
        string? InvestigatorName,
        DateTime CompletedDate
    );

    public record IncidentCapaResponse(
        Guid Id,
        Guid IncidentId,
        string ActionDescription,
        DateTime TargetCompletionDate,
        string ResponsiblePersonName,
        bool IsImplemented,
        DateTime? ImplementedDate,
        string? VerificationNotes
    );

    public record SafetyIncidentResponse(
        Guid Id,
        string IncidentNumber,
        DateTime IncidentDate,
        IncidentCategory Category,
        IncidentSeverity Severity,
        string Location,
        Guid? PatientId,
        string? PatientName,
        string? ReporterName,
        string Description,
        string ImmediateActionTaken,
        IncidentStatus Status,
        bool IsSentinelEvent,
        IReadOnlyList<IncidentRcaResponse> RootCauseAnalyses,
        IReadOnlyList<IncidentCapaResponse> CapaActions
    );

    public record AddRcaRequest(
        string Methodology,
        string PrimaryRootCause,
        string ContributingFactors
    );

    public record AddCapaRequest(
        string ActionDescription,
        DateTime TargetCompletionDate,
        string ResponsiblePersonName
    );

    public record ImplementCapaRequest(
        string VerificationNotes
    );

    public record CreateHaiRecordRequest(
        Guid PatientId,
        HaiType InfectionType,
        string PathogenIdentified,
        string AntibiogramSensitivity,
        string DepartmentWard,
        int DeviceDaysCount,
        bool IsInfectionControlled,
        string? Notes
    );

    public record HaiRecordResponse(
        Guid Id,
        Guid PatientId,
        string? PatientName,
        HaiType InfectionType,
        DateTime DiagnosedDate,
        string PathogenIdentified,
        string AntibiogramSensitivity,
        string DepartmentWard,
        int DeviceDaysCount,
        bool IsInfectionControlled,
        string? InfectionControlNurseName,
        string? Notes
    );
}
