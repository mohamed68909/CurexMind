using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Clinic.Requests;
using CurexMind.API.Contracts.Clinic.Respones;

namespace CurexMind.API.Services.Interface
{
    public interface IClinicService
    {
        Task<Result<PagedClinicResponse>> GetAllAsync(
            string? search = null,
            bool? isActive = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        Task<Result<ClinicDetailsResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<ClinicDetailsResponse>> CreateAsync(CreateClinicRequest request, CancellationToken cancellationToken = default);
        Task<Result<ClinicDetailsResponse>> UpdateAsync(Guid id, UpdateClinicRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
