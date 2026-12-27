using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Extentions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CurexMind.API.Hubs
{
    [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Nurse.Name},{DefaultRoles.LabTechnician.Name},{DefaultRoles.Pharmacist.Name},{DefaultRoles.Accountant.Name}")]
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
            if (string.IsNullOrWhiteSpace(doctorId))
                return;

            var user = Context.User;
            var isElevatedOrFrontDesk =
                user != null && (
                    user.IsAdmin() ||
                    user.IsInRole(DefaultRoles.Manager.Name) ||
                    user.IsInRole(DefaultRoles.Receptionist.Name));

            if (!isElevatedOrFrontDesk)
            {
                var callerDoctorId = user?.GetDoctorId();
                if (!Guid.TryParse(doctorId, out var requestedDoctorId) ||
                    !callerDoctorId.HasValue ||
                    callerDoctorId.Value != requestedDoctorId)
                {
                    throw new HubException("Forbidden");
                }
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Doctor_{doctorId.ToLowerInvariant()}");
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
