using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Patient.Requests
{
    public record CreatePatientConditionRequest(
        string ConditionName,
        string? ICD10Code = null,
        ConditionStatus Status = ConditionStatus.Active,
        DateTime? DiagnosedDate = null,
        string? Notes = null
    );

    public record UpdatePatientConditionRequest(
        string ConditionName,
        string? ICD10Code = null,
        ConditionStatus Status = ConditionStatus.Active,
        DateTime? DiagnosedDate = null,
        string? Notes = null
    );

    public record PatientConditionResponse(
        Guid Id,
        Guid PatientId,
        string ConditionName,
        string? ICD10Code,
        ConditionStatus Status,
        DateTime? DiagnosedDate,
        string? Notes
    );
}
