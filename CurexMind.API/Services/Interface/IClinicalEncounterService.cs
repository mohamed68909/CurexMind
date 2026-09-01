using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;

namespace CurexMind.API.Services.Interface
{
    public interface IClinicalEncounterService
    {
        Task<Result<ClinicalEncounterResponse>> CreateEncounterAsync(CreateClinicalEncounterRequest request, CancellationToken cancellationToken = default);
        Task<Result<ClinicalEncounterResponse>> UpdateEncounterAsync(Guid encounterId, UpdateClinicalEncounterRequest request, CancellationToken cancellationToken = default);
        Task<Result<ClinicalEncounterResponse>> GetEncounterByIdAsync(Guid encounterId, CancellationToken cancellationToken = default);
        Task<Result<ClinicalEncounterResponse>> SignOffEncounterAsync(Guid encounterId, string doctorUserId, SignOffEncounterRequest request, CancellationToken cancellationToken = default);
        Task<Result<EncounterAddendumResponse>> AddAddendumAsync(Guid encounterId, string doctorUserId, CreateEncounterAddendumRequest request, CancellationToken cancellationToken = default);

        Task<Result<PrescriptionResponse>> CreatePrescriptionAsync(CreatePrescriptionRequest request, CancellationToken cancellationToken = default);
        Task<Result<PrescriptionResponse>> GetPrescriptionByIdAsync(Guid prescriptionId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PrescriptionResponse>>> GetPrescriptionsByPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        Task<Result<DiagnosticOrderResponse>> CreateDiagnosticOrderAsync(CreateDiagnosticOrderRequest request, CancellationToken cancellationToken = default);
        Task<Result<DiagnosticOrderResponse>> GetDiagnosticOrderByIdAsync(Guid orderId, CancellationToken cancellationToken = default);
        Task<Result<DiagnosticOrderItemResponse>> UpdateDiagnosticOrderItemAsync(Guid orderId, Guid itemId, UpdateDiagnosticOrderItemRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<DiagnosticOrderResponse>>> GetDiagnosticOrdersByPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<EncounterTimelineItemResponse>>> GetPatientTimelineAsync(Guid patientId, CancellationToken cancellationToken = default);
    }
}
