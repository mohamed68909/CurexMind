using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Patient.Responses
{
    public record PatientListResponseDto
    (
        Guid PatientId,
        string MedicalRecordNumber,
        string FullName,
        Gender Gender,
        int Age,
        BloodType BloodType,
        string? PhoneNumber,
        string? NationalId,
        string? Address
    );

    public record PagedPatientResponse
    (
        IEnumerable<PatientListResponseDto> Data,
        int TotalCount,
        int Page,
        int PageSize,
        int TotalPages
    );
}
