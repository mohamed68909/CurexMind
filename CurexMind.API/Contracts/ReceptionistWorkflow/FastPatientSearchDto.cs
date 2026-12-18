using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.ReceptionistWorkflow
{
    public record FastPatientSearchResult(
        Guid PatientId,
        string MedicalRecordNumber,
        string FullName,
        string PhoneNumber,
        string? NationalId,
        string? PassportNumber,
        Gender Gender,
        int Age,
        BloodType BloodType,
        decimal OutstandingBalance,
        DateTime? NextAppointmentDate,
        string? NextDoctorName,
        string? ProfileImageUrl,
        double MatchScore = 1.0,
        string MatchType = "Exact"
    );
}
