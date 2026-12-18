using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;

namespace CurexMind.API.Services.Interface
{
    public interface IClinicalOrderSetService
    {
        Task<Result<ClinicalOrderSetResponse>> CreateOrderSetAsync(CreateClinicalOrderSetRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ClinicalOrderSetResponse>>> GetOrderSetsAsync(string? specialty = null, Guid? doctorId = null, CancellationToken cancellationToken = default);
        Task<Result<ClinicalOrderSetResponse>> GetOrderSetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<ApplyOrderSetResponse>> ApplyOrderSetToEncounterAsync(Guid encounterId, Guid orderSetId, CancellationToken cancellationToken = default);
    }
}
