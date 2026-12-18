using CurexMind.API.Contracts.DoctorWorkflow;

namespace CurexMind.API.Hubs
{
    public interface IQueueDisplayClient
    {
        Task PatientCalled(PatientCalledBroadcastDto payload);
        Task QueueStateChanged(QueueStateChangedBroadcastDto payload);
        Task DoctorQueueUpdated(DoctorQueueSummaryResponse summary);
    }
}
