namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record CreateDoctorScheduleRequest(
        Guid DoctorId,
        Guid ClinicId,
        DayOfWeek DayOfWeek,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int SlotDurationMinutes = 15,
        int MaxPatientsPerDay = 30,
        string? Notes = null
    );

    public record UpdateDoctorScheduleRequest(
        DayOfWeek DayOfWeek,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int SlotDurationMinutes = 15,
        int MaxPatientsPerDay = 30,
        bool IsActive = true,
        string? Notes = null
    );

    public record DoctorScheduleResponse(
        Guid Id,
        Guid DoctorId,
        string? DoctorName,
        Guid ClinicId,
        string? ClinicName,
        DayOfWeek DayOfWeek,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int SlotDurationMinutes,
        int MaxPatientsPerDay,
        bool IsActive,
        string? Notes
    );

    public record CreateDoctorLeaveRequest(
        DateTime StartDate,
        DateTime EndDate,
        string Reason
    );

    public record DoctorLeaveResponse(
        Guid Id,
        Guid DoctorId,
        DateTime StartDate,
        DateTime EndDate,
        string Reason,
        bool IsApproved
    );

    public record AvailableSlotResponse(
        DateTime SlotTime,
        int DurationMinutes,
        bool IsBooked
    );
}
