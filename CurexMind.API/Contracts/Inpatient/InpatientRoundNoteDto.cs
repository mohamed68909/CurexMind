using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Inpatient
{
    public record CreateInpatientRoundNoteRequest(
        string ShiftName, // Morning, Evening, Night
        int PainScore, // 1-10
        string? DietStatus,
        string? MobilityStatus,
        string? IvLinesCatheters,
        string ProgressNotes
    );

    public record InpatientRoundNoteResponse(
        Guid Id,
        Guid StayId,
        string ShiftName,
        int PainScore,
        string? DietStatus,
        string? MobilityStatus,
        string? IvLinesCatheters,
        string ProgressNotes,
        string? NurseStaffId,
        string? NurseStaffName,
        DateTime RecordedAt
    );

    public record ScheduleMarItemRequest(
        Guid? PrescriptionItemId,
        string MedicationName,
        string Dosage,
        MedicationRoute Route,
        DateTime ScheduledTime,
        string? Notes
    );

    public record AdministerMarItemRequest(
        MarStatus Status, // Given, Refused, Held, Missed
        string? Notes
    );

    public record InpatientMarItemResponse(
        Guid Id,
        Guid StayId,
        Guid? PrescriptionItemId,
        string MedicationName,
        string Dosage,
        MedicationRoute Route,
        DateTime ScheduledTime,
        DateTime? AdministeredTime,
        string? AdministeredByNurseId,
        string? AdministeredByNurseName,
        MarStatus Status,
        string? Notes
    );
}
