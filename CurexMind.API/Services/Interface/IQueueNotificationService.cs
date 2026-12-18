using CurexMind.API.Contracts.DoctorWorkflow;

namespace CurexMind.API.Services.Interface
{
    public interface IQueueNotificationService
    {
        Task NotifyPatientCalledAsync(PatientCalledBroadcastDto payload, CancellationToken cancellationToken = default);
        Task NotifyQueueStateChangedAsync(QueueStateChangedBroadcastDto payload, CancellationToken cancellationToken = default);
        Task NotifyDoctorQueueUpdatedAsync(Guid doctorId, DoctorQueueSummaryResponse summary, CancellationToken cancellationToken = default);
    }
}
