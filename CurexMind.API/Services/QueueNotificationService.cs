using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Hubs;
using CurexMind.API.Services.Interface;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class QueueNotificationService : IQueueNotificationService
    {
        private readonly IHubContext<QueueDisplayHub, IQueueDisplayClient> _hubContext;
        private readonly ILogger<QueueNotificationService> _logger;

        public QueueNotificationService(
            IHubContext<QueueDisplayHub, IQueueDisplayClient> hubContext,
            ILogger<QueueNotificationService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task NotifyPatientCalledAsync(PatientCalledBroadcastDto payload, CancellationToken cancellationToken = default)
        {
            try
            {
                var clinicGroup = $"Clinic_{payload.ClinicId.ToString().ToLowerInvariant()}";
                var doctorGroup = $"Doctor_{payload.DoctorId.ToString().ToLowerInvariant()}";

                // Broadcast to clinic display TV and doctor's console only (not all clients)
                await _hubContext.Clients.Group(clinicGroup).PatientCalled(payload);
                await _hubContext.Clients.Group(doctorGroup).PatientCalled(payload);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to broadcast PatientCalled SignalR notification for QueueId {QueueId}", payload.QueueId);
            }
        }

        public async Task NotifyQueueStateChangedAsync(QueueStateChangedBroadcastDto payload, CancellationToken cancellationToken = default)
        {
            try
            {
                var clinicGroup = $"Clinic_{payload.ClinicId.ToString().ToLowerInvariant()}";
                var doctorGroup = $"Doctor_{payload.DoctorId.ToString().ToLowerInvariant()}";

                await _hubContext.Clients.Group(clinicGroup).QueueStateChanged(payload);
                await _hubContext.Clients.Group(doctorGroup).QueueStateChanged(payload);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to broadcast QueueStateChanged SignalR notification for QueueId {QueueId}", payload.QueueId);
            }
        }

        public async Task NotifyDoctorQueueUpdatedAsync(Guid doctorId, DoctorQueueSummaryResponse summary, CancellationToken cancellationToken = default)
        {
            try
            {
                var doctorGroup = $"Doctor_{doctorId.ToString().ToLowerInvariant()}";
                await _hubContext.Clients.Group(doctorGroup).DoctorQueueUpdated(summary);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to broadcast DoctorQueueUpdated SignalR notification for DoctorId {DoctorId}", doctorId);
            }
        }
    }
}
