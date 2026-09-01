using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Responses;

namespace CurexMind.API.Contracts.Patient.Respones
{
    public record PatientMedicalProfileResponse(
        PatientResponseDto Demographics,
        IReadOnlyList<EmergencyContactResponse> EmergencyContacts,
        IReadOnlyList<PatientAllergyResponse> Allergies,
        IReadOnlyList<PatientConditionResponse> Conditions,
        VitalSignsResponse? LatestVitalSigns,
        IReadOnlyList<PatientDocumentResponse> RecentDocuments
    );
}
