using CurexMind.API.Enums;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Contracts.Patient.Requests
{
    public record PatientRequestDto
    (
        string FullName,
        string UserName,
        Gender Gender,
        DateTime DateOfBirth,
        SocialStatus SocialStatus,
        IFormFile? ProfileImage,
        string PhoneNumber,
        string Email,
        string? NationalId,
        string? PassportNumber,
        BloodType BloodType = BloodType.Unknown,
        string? Occupation = null,
        string? Address = null,
        string? City = null,
        string? Governorate = null,
        string? Notes = null,
        InitialBooking? InitialBooking = null
    );

    public record InitialBooking
    (
        Guid ClinicId,
        Guid DoctorId,
        AppointmentType AppointmentType,
        DateTime? AppointmentDate,
        string? Notes
    );
}
