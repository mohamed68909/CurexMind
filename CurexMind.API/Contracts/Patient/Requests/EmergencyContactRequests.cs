using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Patient.Requests
{
    public record CreateEmergencyContactRequest(
        string FullName,
        RelationshipType Relationship,
        string PhoneNumber,
        string? AlternativePhoneNumber = null,
        bool IsPrimary = false,
        string? Notes = null
    );

    public record UpdateEmergencyContactRequest(
        string FullName,
        RelationshipType Relationship,
        string PhoneNumber,
        string? AlternativePhoneNumber = null,
        bool IsPrimary = false,
        string? Notes = null
    );

    public record EmergencyContactResponse(
        Guid Id,
        Guid PatientId,
        string FullName,
        RelationshipType Relationship,
        string PhoneNumber,
        string? AlternativePhoneNumber,
        bool IsPrimary,
        string? Notes
    );
}
