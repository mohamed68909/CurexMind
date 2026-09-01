using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Patient.Respones
{
    public record PatientResponseDto
    (
        Guid PatientId,
        string MedicalRecordNumber,
        string FullName,
        Gender Gender,
        DateTime DateOfBirth,
        int Age,
        SocialStatus SocialStatus,
        BloodType BloodType,
        string PhoneNumber,
        string? Email,
        string? NationalId,
        string? PassportNumber,
        string? Occupation,
        string? Address,
        string? City,
        string? Governorate,
        string? Notes,
        string? ProfileImageUrl,
        DateTime CreatedDate
    );
}
