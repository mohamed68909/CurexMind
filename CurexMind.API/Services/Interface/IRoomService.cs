using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Rooms.Requests;
using CurexMind.API.Contracts.Rooms.Responses;
using CurexMind.API.Enums;

namespace CurexMind.API.Services.Interface
{
    public interface IRoomService
    {
        Task<Result<PagedRoomResponse>> GetAllAsync(
            Guid? clinicId = null,
            RoomType? type = null,
            bool? isActive = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        Task<Result<RoomResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<RoomResponse>> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken = default);
        Task<Result<RoomResponse>> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
