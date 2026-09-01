using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Patient.Requests
{
    public record CreatePatientAllergyRequest(
        string Allergen,
        AllergenType AllergenType,
        AllergySeverity Severity,
        string Reaction,
        DateTime? DiagnosedDate = null,
        string? Notes = null
    );

    public record PatientAllergyResponse(
        Guid Id,
        Guid PatientId,
        string Allergen,
        AllergenType AllergenType,
        AllergySeverity Severity,
        string Reaction,
        DateTime? DiagnosedDate,
        string? Notes
    );
}
