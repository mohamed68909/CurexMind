using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Inpatient
{
    public record WardBedMapResponse(
        Guid ClinicId,
        string ClinicName,
        int TotalRooms,
        int TotalBeds,
        int OccupiedBeds,
        int AvailableBeds,
        int CleaningBeds,
        int MaintenanceBeds,
        IReadOnlyList<RoomBedOverview> Rooms
    );

    public record RoomBedOverview(
        Guid RoomId,
        string RoomNumber,
        string RoomName,
        RoomType RoomType,
        bool IsActive,
        IReadOnlyList<BedOverview> Beds
    );

    public record BedOverview(
        Guid BedId,
        string BedNumber,
        BedStatus Status,
        decimal DailyRateEGP,
        Guid? CurrentStayId,
        Guid? CurrentPatientId,
        string? CurrentPatientName,
        string? CurrentPatientMrn,
        DateTime? AdmittedAt
    );
}
