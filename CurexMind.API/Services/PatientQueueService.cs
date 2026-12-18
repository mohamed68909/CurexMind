using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class PatientQueueService : IPatientQueueService
    {
        private readonly ApplicationDbContext _context;
        private readonly IQueueNotificationService _notificationService;
        private readonly ILogger<PatientQueueService> _logger;

        public PatientQueueService(
            ApplicationDbContext context,
            IQueueNotificationService notificationService,
            ILogger<PatientQueueService> logger)
        {
            _context = context;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<Result<PatientQueueResponse>> CheckInPatientAsync(CheckInPatientQueueRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);
            if (patient == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.PatientNotFound);
            }

            var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);
            if (doctor == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var clinic = await _context.Clinics.FirstOrDefaultAsync(c => c.Id == request.ClinicId, cancellationToken);
            if (clinic == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.ClinicNotFound);
            }

            var today = DateTime.UtcNow.Date;

            // Check if already active in queue today for this doctor
            var alreadyActive = await _context.PatientQueueEntries
                .AnyAsync(q => q.PatientId == request.PatientId &&
                               q.DoctorId == request.DoctorId &&
                               q.QueueDate == today &&
                               (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Called || q.Status == QueueStatus.InConsultation),
                          cancellationToken);

            if (alreadyActive)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.QueueAlreadyCheckedIn);
            }

            // Calculate next sequential queue number for today
            var maxQueueNumber = await _context.PatientQueueEntries
                .Where(q => q.DoctorId == request.DoctorId && q.QueueDate == today)
                .Select(q => (int?)q.QueueNumber)
                .MaxAsync(cancellationToken) ?? 0;

            var queueEntry = new PatientQueueEntry
            {
                Id = Guid.NewGuid(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                ClinicId = request.ClinicId,
                AppointmentId = request.AppointmentId,
                QueueNumber = maxQueueNumber + 1,
                Status = QueueStatus.Waiting,
                QueueDate = today,
                CheckInTime = DateTime.UtcNow,
                Notes = request.Notes?.Trim()
            };

            await _context.PatientQueueEntries.AddAsync(queueEntry, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // SignalR Live State Notification
            await _notificationService.NotifyQueueStateChangedAsync(new QueueStateChangedBroadcastDto(
                EventType: "CheckedIn",
                QueueId: queueEntry.Id,
                DoctorId: queueEntry.DoctorId,
                ClinicId: queueEntry.ClinicId,
                QueueNumber: queueEntry.QueueNumber,
                Status: queueEntry.Status.ToString(),
                Timestamp: DateTime.UtcNow
            ), cancellationToken);

            return Result.Success(MapToResponse(queueEntry, patient, doctor, clinic));
        }

        public async Task<Result<PatientQueueResponse>> CallPatientAsync(Guid queueId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.PatientQueueEntries
                .Include(q => q.Patient).ThenInclude(p => p!.User)
                .Include(q => q.Doctor).ThenInclude(d => d!.User)
                .Include(q => q.Clinic)
                .FirstOrDefaultAsync(q => q.Id == queueId, cancellationToken);

            if (entry == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.QueueEntryNotFound);
            }

            entry.Status = QueueStatus.Called;
            entry.CalledTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var patientName = entry.Patient?.User?.FullName ?? entry.Patient?.MedicalRecordNumber ?? "Patient";
            var doctorName = entry.Doctor?.FullName ?? entry.Doctor?.User?.FullName ?? "Doctor";
            var clinicName = entry.Clinic?.Name ?? "Clinic";
            var roomNumber = entry.Clinic?.Location ?? "Room 1";

            // SignalR Public TV Chime and Display Notification
            await _notificationService.NotifyPatientCalledAsync(new PatientCalledBroadcastDto(
                QueueId: entry.Id,
                QueueNumber: entry.QueueNumber,
                PatientName: patientName,
                MedicalRecordNumber: entry.Patient?.MedicalRecordNumber ?? "N/A",
                DoctorId: entry.DoctorId,
                DoctorName: doctorName,
                ClinicId: entry.ClinicId,
                ClinicName: clinicName,
                RoomNumber: roomNumber,
                CalledAt: entry.CalledTime.Value
            ), cancellationToken);

            await _notificationService.NotifyQueueStateChangedAsync(new QueueStateChangedBroadcastDto(
                EventType: "Called",
                QueueId: entry.Id,
                DoctorId: entry.DoctorId,
                ClinicId: entry.ClinicId,
                QueueNumber: entry.QueueNumber,
                Status: entry.Status.ToString(),
                Timestamp: DateTime.UtcNow
            ), cancellationToken);

            return Result.Success(MapToResponse(entry, entry.Patient!, entry.Doctor!, entry.Clinic!));
        }

        public async Task<Result<PatientQueueResponse>> StartConsultationAsync(Guid queueId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.PatientQueueEntries
                .Include(q => q.Patient).ThenInclude(p => p!.User)
                .Include(q => q.Doctor).ThenInclude(d => d!.User)
                .Include(q => q.Clinic)
                .FirstOrDefaultAsync(q => q.Id == queueId, cancellationToken);

            if (entry == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.QueueEntryNotFound);
            }

            entry.Status = QueueStatus.InConsultation;
            entry.ConsultationStartTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await _notificationService.NotifyQueueStateChangedAsync(new QueueStateChangedBroadcastDto(
                EventType: "ConsultationStarted",
                QueueId: entry.Id,
                DoctorId: entry.DoctorId,
                ClinicId: entry.ClinicId,
                QueueNumber: entry.QueueNumber,
                Status: entry.Status.ToString(),
                Timestamp: DateTime.UtcNow
            ), cancellationToken);

            return Result.Success(MapToResponse(entry, entry.Patient!, entry.Doctor!, entry.Clinic!));
        }

        public async Task<Result<PatientQueueResponse>> CompleteConsultationAsync(Guid queueId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.PatientQueueEntries
                .Include(q => q.Patient).ThenInclude(p => p!.User)
                .Include(q => q.Doctor).ThenInclude(d => d!.User)
                .Include(q => q.Clinic)
                .FirstOrDefaultAsync(q => q.Id == queueId, cancellationToken);

            if (entry == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.QueueEntryNotFound);
            }

            entry.Status = QueueStatus.Completed;
            entry.ConsultationEndTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await _notificationService.NotifyQueueStateChangedAsync(new QueueStateChangedBroadcastDto(
                EventType: "ConsultationCompleted",
                QueueId: entry.Id,
                DoctorId: entry.DoctorId,
                ClinicId: entry.ClinicId,
                QueueNumber: entry.QueueNumber,
                Status: entry.Status.ToString(),
                Timestamp: DateTime.UtcNow
            ), cancellationToken);

            return Result.Success(MapToResponse(entry, entry.Patient!, entry.Doctor!, entry.Clinic!));
        }

        public async Task<Result<PatientQueueResponse>> MarkNoShowAsync(Guid queueId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.PatientQueueEntries
                .Include(q => q.Patient).ThenInclude(p => p!.User)
                .Include(q => q.Doctor).ThenInclude(d => d!.User)
                .Include(q => q.Clinic)
                .FirstOrDefaultAsync(q => q.Id == queueId, cancellationToken);

            if (entry == null)
            {
                return Result.Failure<PatientQueueResponse>(DoctorWorkflowErrors.QueueEntryNotFound);
            }

            entry.Status = QueueStatus.NoShow;

            await _context.SaveChangesAsync(cancellationToken);

            await _notificationService.NotifyQueueStateChangedAsync(new QueueStateChangedBroadcastDto(
                EventType: "NoShow",
                QueueId: entry.Id,
                DoctorId: entry.DoctorId,
                ClinicId: entry.ClinicId,
                QueueNumber: entry.QueueNumber,
                Status: entry.Status.ToString(),
                Timestamp: DateTime.UtcNow
            ), cancellationToken);

            return Result.Success(MapToResponse(entry, entry.Patient!, entry.Doctor!, entry.Clinic!));
        }

        public async Task<Result<DoctorQueueSummaryResponse>> GetDoctorDailyQueueAsync(Guid doctorId, DateTime? date = null, CancellationToken cancellationToken = default)
        {
            var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == doctorId, cancellationToken);
            if (doctor == null)
            {
                return Result.Failure<DoctorQueueSummaryResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var targetDate = (date ?? DateTime.UtcNow).Date;

            var entries = await _context.PatientQueueEntries
                .Where(q => q.DoctorId == doctorId && q.QueueDate == targetDate)
                .Include(q => q.Patient).ThenInclude(p => p!.User)
                .Include(q => q.Clinic)
                .OrderBy(q => q.QueueNumber)
                .ToListAsync(cancellationToken);

            var mappedList = entries.Select(e => MapToResponse(e, e.Patient!, doctor, e.Clinic!)).ToList();

            var currentPatient = mappedList.FirstOrDefault(q => q.Status == QueueStatus.InConsultation);

            return Result.Success(new DoctorQueueSummaryResponse(
                DoctorId: doctor.Id,
                DoctorName: doctor.FullName ?? doctor.User?.FullName ?? "Unknown",
                Date: targetDate,
                TotalWaiting: mappedList.Count(q => q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Called),
                TotalInConsultation: mappedList.Count(q => q.Status == QueueStatus.InConsultation),
                TotalCompleted: mappedList.Count(q => q.Status == QueueStatus.Completed),
                TotalNoShow: mappedList.Count(q => q.Status == QueueStatus.NoShow),
                CurrentPatient: currentPatient,
                Queue: mappedList
            ));
        }

        public async Task<Result<IReadOnlyList<PatientQueueResponse>>> GetClinicDailyQueueAsync(Guid clinicId, DateTime? date = null, CancellationToken cancellationToken = default)
        {
            var targetDate = (date ?? DateTime.UtcNow).Date;

            var entries = await _context.PatientQueueEntries
                .Where(q => q.ClinicId == clinicId && q.QueueDate == targetDate)
                .Include(q => q.Patient).ThenInclude(p => p!.User)
                .Include(q => q.Doctor).ThenInclude(d => d!.User)
                .Include(q => q.Clinic)
                .OrderBy(q => q.QueueNumber)
                .ToListAsync(cancellationToken);

            var list = entries.Select(e => MapToResponse(e, e.Patient!, e.Doctor!, e.Clinic!)).ToList();
            return Result.Success<IReadOnlyList<PatientQueueResponse>>(list);
        }

        private static PatientQueueResponse MapToResponse(PatientQueueEntry entry, Patient patient, Doctor doctor, Clinic clinic)
        {
            return new PatientQueueResponse(
                entry.Id,
                entry.PatientId,
                patient.User?.FullName ?? "Unknown",
                patient.MedicalRecordNumber,
                entry.DoctorId,
                doctor.FullName ?? doctor.User?.FullName ?? "Unknown",
                entry.ClinicId,
                clinic.Name,
                entry.AppointmentId,
                entry.QueueNumber,
                entry.Status,
                entry.QueueDate,
                entry.CheckInTime,
                entry.CalledTime,
                entry.ConsultationStartTime,
                entry.ConsultationEndTime,
                entry.Notes
            );
        }
    }
}
