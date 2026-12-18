namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record PatientCalledBroadcastDto(
        Guid QueueId,
        int QueueNumber,
        string PatientName,
        string MedicalRecordNumber,
        Guid DoctorId,
        string DoctorName,
        Guid ClinicId,
        string ClinicName,
        string RoomNumber,
        DateTime CalledAt,
        string ChimeAudioAlert = "ding-dong-call"
    );

    public record QueueStateChangedBroadcastDto(
        string EventType, // "CheckedIn", "Called", "ConsultationStarted", "ConsultationCompleted", "NoShow"
        Guid QueueId,
        Guid DoctorId,
        Guid ClinicId,
        int QueueNumber,
        string Status,
        DateTime Timestamp
    );
}
