namespace CurexMind.API.Contracts.ReceptionistWorkflow
{
    public record DoctorAvailabilityStatus(
        Guid DoctorId,
        string DoctorName,
        string Specialization,
        Guid ClinicId,
        string ClinicName,
        bool IsOnDutyToday,
        bool IsCurrentlyAvailable,
        string ShiftHours,
        int PatientsWaiting,
        int PatientsInConsultation,
        int PatientsCompleted,
        int EstimatedWaitTimeMinutes,
        decimal ConsultationFee
    );

    public record ClinicAvailabilityOverview(
        Guid ClinicId,
        string ClinicName,
        int TotalDoctorsOnDuty,
        int TotalPatientsWaiting,
        IReadOnlyList<DoctorAvailabilityStatus> Doctors
    );
}
