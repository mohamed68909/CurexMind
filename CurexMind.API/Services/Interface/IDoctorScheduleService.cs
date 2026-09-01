using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;

namespace CurexMind.API.Services.Interface
{
    public interface IDoctorScheduleService
    {
        Task<Result<IReadOnlyList<DoctorScheduleResponse>>> GetSchedulesByDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<DoctorScheduleResponse>>> GetSchedulesByClinicAsync(Guid clinicId, CancellationToken cancellationToken = default);
        Task<Result<DoctorScheduleResponse>> CreateScheduleAsync(CreateDoctorScheduleRequest request, CancellationToken cancellationToken = default);
        Task<Result<DoctorScheduleResponse>> UpdateScheduleAsync(Guid scheduleId, UpdateDoctorScheduleRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteScheduleAsync(Guid scheduleId, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<DoctorLeaveResponse>>> GetLeavesByDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default);
        Task<Result<DoctorLeaveResponse>> CreateLeaveAsync(Guid doctorId, CreateDoctorLeaveRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteLeaveAsync(Guid leaveId, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<AvailableSlotResponse>>> GetAvailableSlotsAsync(Guid doctorId, Guid clinicId, DateOnly date, CancellationToken cancellationToken = default);
    }
}
