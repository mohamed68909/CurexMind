using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Staff.Requests;
using CurexMind.API.Contracts.Staff.Responses;

namespace CurexMind.API.Services.Interface
{
    public interface IStaffService
    {
        Task<Result<PagedStaffResponse>> GetAllAsync(
            Guid? clinicId = null,
            string? role = null,
            string? search = null,
            bool? isDisabled = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        Task<Result<StaffDetailsResponse>> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task<Result<StaffDetailsResponse>> CreateAsync(CreateStaffRequest request, bool callerIsAdmin = false, CancellationToken cancellationToken = default);
        Task<Result<StaffDetailsResponse>> UpdateAsync(string id, UpdateStaffRequest request, bool callerIsAdmin = false, CancellationToken cancellationToken = default);
        Task<Result<StaffDetailsResponse>> ToggleStatusAsync(string id, string currentUserId, bool callerIsAdmin = false, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(string id, string currentUserId, bool callerIsAdmin = false, CancellationToken cancellationToken = default);
    }
}
