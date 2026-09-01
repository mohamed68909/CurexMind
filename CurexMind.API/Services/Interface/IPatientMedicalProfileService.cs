using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Enums;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Services.Interface
{
    public interface IPatientMedicalProfileService
    {
        // Aggregated Medical Profile
        Task<Result<PatientMedicalProfileResponse>> GetMedicalProfileAsync(Guid patientId, CancellationToken cancellationToken = default);

        // Emergency Contacts
        Task<Result<IReadOnlyList<EmergencyContactResponse>>> GetEmergencyContactsAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<EmergencyContactResponse>> AddEmergencyContactAsync(Guid patientId, CreateEmergencyContactRequest request, CancellationToken cancellationToken = default);
        Task<Result<EmergencyContactResponse>> UpdateEmergencyContactAsync(Guid patientId, Guid contactId, UpdateEmergencyContactRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteEmergencyContactAsync(Guid patientId, Guid contactId, CancellationToken cancellationToken = default);

        // Allergies
        Task<Result<IReadOnlyList<PatientAllergyResponse>>> GetAllergiesAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<PatientAllergyResponse>> AddAllergyAsync(Guid patientId, CreatePatientAllergyRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAllergyAsync(Guid patientId, Guid allergyId, CancellationToken cancellationToken = default);

        // Chronic Diseases / Conditions
        Task<Result<IReadOnlyList<PatientConditionResponse>>> GetConditionsAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<PatientConditionResponse>> AddConditionAsync(Guid patientId, CreatePatientConditionRequest request, CancellationToken cancellationToken = default);
        Task<Result<PatientConditionResponse>> UpdateConditionAsync(Guid patientId, Guid conditionId, UpdatePatientConditionRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteConditionAsync(Guid patientId, Guid conditionId, CancellationToken cancellationToken = default);

        // Vital Signs
        Task<Result<IReadOnlyList<VitalSignsResponse>>> GetVitalSignsHistoryAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<VitalSignsResponse>> GetLatestVitalSignsAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<VitalSignsResponse>> RecordVitalSignsAsync(Guid patientId, string staffUserId, RecordVitalSignsRequest request, CancellationToken cancellationToken = default);

        // Patient Documents
        Task<Result<IReadOnlyList<PatientDocumentResponse>>> GetDocumentsAsync(Guid patientId, DocumentCategory? category = null, CancellationToken cancellationToken = default);
        Task<Result<PatientDocumentResponse>> UploadDocumentAsync(Guid patientId, string staffUserId, UploadPatientDocumentRequest request, CancellationToken cancellationToken = default);
        Task<Result<(byte[] Bytes, string ContentType, string FileName)>> DownloadDocumentAsync(Guid patientId, Guid documentId, CancellationToken cancellationToken = default);
        Task<Result> DeleteDocumentAsync(Guid patientId, Guid documentId, CancellationToken cancellationToken = default);
    }
}
