using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Enums;

namespace CurexMind.API.Services.Interface
{
    public interface IPatientQueueService
    {
        Task<Result<PatientQueueResponse>> CheckInPatientAsync(CheckInPatientQueueRequest request, CancellationToken cancellationToken = default);
        Task<Result<PatientQueueResponse>> CallPatientAsync(Guid queueId, CancellationToken cancellationToken = default);
        Task<Result<PatientQueueResponse>> StartConsultationAsync(Guid queueId, CancellationToken cancellationToken = default);
        Task<Result<PatientQueueResponse>> CompleteConsultationAsync(Guid queueId, CancellationToken cancellationToken = default);
        Task<Result<PatientQueueResponse>> MarkNoShowAsync(Guid queueId, CancellationToken cancellationToken = default);
        Task<Result<DoctorQueueSummaryResponse>> GetDoctorDailyQueueAsync(Guid doctorId, DateTime? date = null, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PatientQueueResponse>>> GetClinicDailyQueueAsync(Guid clinicId, DateTime? date = null, CancellationToken cancellationToken = default);
    }
}
