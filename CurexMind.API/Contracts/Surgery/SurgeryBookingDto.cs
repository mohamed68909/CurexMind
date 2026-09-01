using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Surgery
{
    public record BookSurgeryRequest(
        Guid PatientId,
        Guid RoomId, // OR Theater Room
        Guid LeadSurgeonId,
        Guid? AnesthesiologistId,
        DateTime ScheduledStartTime,
        DateTime ScheduledEndTime,
        string ProcedureName,
        SurgeryType SurgeryType = SurgeryType.Elective,
        string? Notes = null
    );

    public record SurgeryBookingResponse(
        Guid Id,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid RoomId,
        string RoomNumber,
        string RoomName,
        Guid LeadSurgeonId,
        string LeadSurgeonName,
        Guid? AnesthesiologistId,
        string? AnesthesiologistName,
        DateTime ScheduledStartTime,
        DateTime ScheduledEndTime,
        string ProcedureName,
        SurgeryType SurgeryType,
        SurgeryStatus Status,
        string? Notes
    );

    public record OrTheaterScheduleResponse(
        Guid RoomId,
        string RoomNumber,
        string RoomName,
        DateTime Date,
        IReadOnlyList<SurgeryBookingResponse> ScheduledSurgeries
    );
}
