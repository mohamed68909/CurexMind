using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Surgery
{
    public record CreatePreOpEvaluationRequest(
        AsaScore AsaScore,
        MallampatiScore MallampatiScore,
        int NpoStatusHours,
        string? AirwayNotes,
        AnesthesiaType AnesthesiaPlan,
        string? CardiacPulmonaryRisk,
        bool IsClearedForSurgery,
        string? PreOpNotes
    );

    public record PreOpEvaluationResponse(
        Guid Id,
        Guid SurgeryBookingId,
        AsaScore AsaScore,
        MallampatiScore MallampatiScore,
        int NpoStatusHours,
        string? AirwayNotes,
        AnesthesiaType AnesthesiaPlan,
        string? CardiacPulmonaryRisk,
        bool IsClearedForSurgery,
        string? PreOpNotes,
        string? EvaluatedByDoctorId,
        string? EvaluatedByDoctorName,
        DateTime EvaluatedAt
    );

    public record ExecuteSignInChecklistRequest(
        string? Notes
    );

    public record ExecuteTimeOutChecklistRequest(
        bool AntibioticProphylaxisGiven,
        string? Notes
    );

    public record ExecuteSignOutChecklistRequest(
        bool SpongesNeedleCountsCorrect,
        bool SpecimensLabeled,
        string? Notes
    );

    public record SurgicalSafetyChecklistResponse(
        Guid Id,
        Guid SurgeryBookingId,
        bool SignInCompleted,
        DateTime? SignInCompletedAt,
        string? SignInNurseName,
        string? SignInNotes,
        bool TimeOutCompleted,
        DateTime? TimeOutCompletedAt,
        string? TimeOutNurseName,
        bool AntibioticProphylaxisGiven,
        string? TimeOutNotes,
        bool SignOutCompleted,
        DateTime? SignOutCompletedAt,
        string? SignOutNurseName,
        bool SpongesNeedleCountsCorrect,
        bool SpecimensLabeled,
        string? SignOutNotes
    );
}
