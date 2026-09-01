using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Inpatient
{
    public record AdmitPatientRequest(
        Guid PatientId,
        Guid BedId,
        Guid? AdmittingDoctorId,
        string Department,
        string AdmissionDiagnosis,
        int EstimatedStayDays,
        string? Notes
    );

    public record InpatientStayResponse(
        Guid Id,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid? BedId,
        string RoomNumber,
        string BedNumber,
        string Department,
        Guid? AdmittingDoctorId,
        string? AdmittingDoctorName,
        StayType StayType,
        StayStatus Status,
        DateTime StartDate,
        DateTime? EndDate,
        int EstimatedStayDays,
        string? AdmissionDiagnosis,
        string? Notes,
        DischargeSummaryResponse? DischargeSummary
    );
}
