using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CurexMind.API.Hubs
{
    [Authorize]
    public class QueueDisplayHub : Hub<IQueueDisplayClient>
    {
        public async Task JoinClinicQueue(string clinicId)
        {
            if (!string.IsNullOrWhiteSpace(clinicId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Clinic_{clinicId.ToLowerInvariant()}");
            }
        }

        public async Task LeaveClinicQueue(string clinicId)
        {
            if (!string.IsNullOrWhiteSpace(clinicId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Clinic_{clinicId.ToLowerInvariant()}");
            }
        }

        public async Task JoinDoctorQueue(string doctorId)
        {
            if (!string.IsNullOrWhiteSpace(doctorId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Doctor_{doctorId.ToLowerInvariant()}");
            }
        }

        public async Task LeaveDoctorQueue(string doctorId)
        {
            if (!string.IsNullOrWhiteSpace(doctorId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Doctor_{doctorId.ToLowerInvariant()}");
            }
        }
    }
}
