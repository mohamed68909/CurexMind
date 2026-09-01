using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Telemedicine;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class TelemedicineAndRpmService : ITelemedicineAndRpmService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TelemedicineAndRpmService> _logger;

        public TelemedicineAndRpmService(
            ApplicationDbContext context,
            ILogger<TelemedicineAndRpmService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Telemedicine Consultation Sessions

        public async Task<Result<TelemedicineSessionResponse>> CreateSessionAsync(CreateTelemedicineSessionRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<TelemedicineSessionResponse>(PatientErrors.NotFound);
            }

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);

            if (doctor == null)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.DoctorNotFound);
            }

            var monthPrefix = $"TELE-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.TelemedicineSessions
                .IgnoreQueryFilters()
                .CountAsync(s => s.SessionCode.StartsWith(monthPrefix), cancellationToken);

            var sessionCode = $"{monthPrefix}{(countThisMonth + 1):D5}";
            var meetingToken = $"jwt-webrtc-{Guid.NewGuid():N}";
            var roomUrl = $"https://telehealth.curexmind.org/v-room/{sessionCode}?token={meetingToken}";

            var session = new TelemedicineSession
            {
                Id = Guid.CreateVersion7(),
                SessionCode = sessionCode,
                AppointmentId = request.AppointmentId,
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                ScheduledStartTime = request.ScheduledStartTime,
                Status = TelemedicineSessionStatus.Scheduled,
                Provider = request.Provider,
                RoomUrl = roomUrl,
                MeetingToken = meetingToken,
                InformedConsentObtained = false,
                IsBilled = false
            };

            await _context.TelemedicineSessions.AddAsync(session, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetSessionByIdAsync(session.Id, cancellationToken);
        }

        public async Task<Result<TelemedicineSessionResponse>> PatientCheckInAsync(Guid sessionId, PatientCheckInRequest request, CancellationToken cancellationToken = default)
        {
            var session = await _context.TelemedicineSessions.FindAsync([sessionId], cancellationToken);
            if (session == null)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.SessionNotFound);
            }

            if (session.Status != TelemedicineSessionStatus.Scheduled && session.Status != TelemedicineSessionStatus.InWaitingRoom)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.InvalidSessionStatus);
            }

            if (!request.AgreeToInformedConsent)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.ConsentRequired);
            }

            session.InformedConsentObtained = true;
            session.ConsentTimestamp = DateTime.UtcNow;
            session.Status = TelemedicineSessionStatus.InWaitingRoom;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetSessionByIdAsync(session.Id, cancellationToken);
        }

        public async Task<Result<TelemedicineSessionResponse>> StartConsultationAsync(Guid sessionId, string doctorUserId, CancellationToken cancellationToken = default)
        {
            var session = await _context.TelemedicineSessions.FindAsync([sessionId], cancellationToken);
            if (session == null)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.SessionNotFound);
            }

            if (session.Status != TelemedicineSessionStatus.InWaitingRoom && session.Status != TelemedicineSessionStatus.Scheduled)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.InvalidSessionStatus);
            }

            session.Status = TelemedicineSessionStatus.InProgress;
            session.ActualStartTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetSessionByIdAsync(session.Id, cancellationToken);
        }

        public async Task<Result<TelemedicineSessionResponse>> CompleteConsultationAsync(Guid sessionId, CompleteConsultationRequest request, string doctorUserId, CancellationToken cancellationToken = default)
        {
            var session = await _context.TelemedicineSessions
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.Doctor).ThenInclude(d => d.User)
                .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

            if (session == null)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.SessionNotFound);
            }

            if (session.Status != TelemedicineSessionStatus.InProgress)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.InvalidSessionStatus);
            }

            session.Status = TelemedicineSessionStatus.Completed;
            session.ActualEndTime = DateTime.UtcNow;
            session.DurationMinutes = (int)Math.Max(1, (session.ActualEndTime.Value - (session.ActualStartTime ?? session.ScheduledStartTime)).TotalMinutes);
            session.DoctorConsultationNotes = request.DoctorConsultationNotes.Trim();
            session.PrescriptionId = request.PrescriptionId;

            // Direct billing charge capture
            if (request.ConsultationFeeEGP > 0)
            {
                var docName = session.Doctor?.FullName ?? session.Doctor?.User?.FullName ?? "Physician";
                var charge = new BillingChargeItem
                {
                    Id = Guid.CreateVersion7(),
                    PatientId = session.PatientId,
                    Category = ChargeCategory.Consultation,
                    ServiceCode = "TELE-CONSULT",
                    Description = $"Telemedicine Virtual Consultation ({session.SessionCode}) - Dr. {docName}",
                    Quantity = 1,
                    UnitPriceEGP = request.ConsultationFeeEGP,
                    TotalAmountEGP = request.ConsultationFeeEGP,
                    ChargedAt = DateTime.UtcNow,
                    IsBilled = false
                };

                await _context.BillingChargeItems.AddAsync(charge, cancellationToken);
                session.IsBilled = true;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return await GetSessionByIdAsync(session.Id, cancellationToken);
        }

        public async Task<Result<TelemedicineSessionResponse>> GetSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            var session = await _context.TelemedicineSessions
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.Doctor).ThenInclude(d => d.User)
                .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

            if (session == null)
            {
                return Result.Failure<TelemedicineSessionResponse>(TelemedicineErrors.SessionNotFound);
            }

            return Result.Success(MapSessionToResponse(session));
        }

        public async Task<Result<IReadOnlyList<TelemedicineSessionResponse>>> GetSessionsForDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default)
        {
            var sessions = await _context.TelemedicineSessions
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.Doctor).ThenInclude(d => d.User)
                .Where(s => s.DoctorId == doctorId)
                .OrderByDescending(s => s.ScheduledStartTime)
                .ToListAsync(cancellationToken);

            var responses = sessions.Select(MapSessionToResponse).ToList();
            return Result.Success<IReadOnlyList<TelemedicineSessionResponse>>(responses);
        }

        public async Task<Result<IReadOnlyList<TelemedicineSessionResponse>>> GetSessionsForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var sessions = await _context.TelemedicineSessions
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.Doctor).ThenInclude(d => d.User)
                .Where(s => s.PatientId == patientId)
                .OrderByDescending(s => s.ScheduledStartTime)
                .ToListAsync(cancellationToken);

            var responses = sessions.Select(MapSessionToResponse).ToList();
            return Result.Success<IReadOnlyList<TelemedicineSessionResponse>>(responses);
        }

        #endregion

        #region Remote Patient Monitoring (RPM) Telemetry

        public async Task<Result<RpmReadingResponse>> IngestRpmReadingAsync(IngestRpmReadingRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<RpmReadingResponse>(PatientErrors.NotFound);
            }

            // Automatic Clinical Threshold & Panic Alert Evaluation
            var (severity, alertMessage) = EvaluateRpmThresholds(request.DeviceType, request.PrimaryValue, request.SecondaryValue);

            var reading = new RpmTelemetryReading
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                DeviceType = request.DeviceType,
                DeviceSerialNumber = request.DeviceSerialNumber.Trim(),
                RecordedAt = DateTime.UtcNow,
                PrimaryValue = request.PrimaryValue,
                SecondaryValue = request.SecondaryValue,
                UnitOfMeasure = request.UnitOfMeasure.Trim(),
                AlertSeverity = severity,
                AlertMessage = alertMessage,
                IsAcknowledgedByClinician = false
            };

            await _context.RpmTelemetryReadings.AddAsync(reading, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new RpmReadingResponse(
                Id: reading.Id,
                PatientId: reading.PatientId,
                PatientName: patient.User?.FullName,
                DeviceType: reading.DeviceType,
                DeviceSerialNumber: reading.DeviceSerialNumber,
                RecordedAt: reading.RecordedAt,
                PrimaryValue: reading.PrimaryValue,
                SecondaryValue: reading.SecondaryValue,
                UnitOfMeasure: reading.UnitOfMeasure,
                AlertSeverity: reading.AlertSeverity,
                AlertMessage: reading.AlertMessage,
                IsAcknowledgedByClinician: reading.IsAcknowledgedByClinician,
                AcknowledgedByStaffName: null,
                AcknowledgedAt: null
            ));
        }

        public async Task<Result<IReadOnlyList<RpmReadingResponse>>> GetPatientRpmReadingsAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var readings = await _context.RpmTelemetryReadings
                .Include(r => r.Patient).ThenInclude(p => p.User)
                .Include(r => r.AcknowledgedByStaffUser)
                .Where(r => r.PatientId == patientId)
                .OrderByDescending(r => r.RecordedAt)
                .ToListAsync(cancellationToken);

            var responses = readings.Select(r => MapReadingToResponse(r, null)).ToList();
            return Result.Success<IReadOnlyList<RpmReadingResponse>>(responses);
        }

        public async Task<Result<IReadOnlyList<RpmReadingResponse>>> GetActiveRpmAlertsAsync(CancellationToken cancellationToken = default)
        {
            var alerts = await _context.RpmTelemetryReadings
                .Include(r => r.Patient).ThenInclude(p => p.User)
                .Where(r => r.AlertSeverity != RpmAlertSeverity.Normal && !r.IsAcknowledgedByClinician)
                .OrderByDescending(r => r.AlertSeverity)
                .ThenByDescending(r => r.RecordedAt)
                .ToListAsync(cancellationToken);

            var responses = alerts.Select(r => MapReadingToResponse(r, null)).ToList();
            return Result.Success<IReadOnlyList<RpmReadingResponse>>(responses);
        }

        public async Task<Result<RpmReadingResponse>> AcknowledgeRpmAlertAsync(Guid readingId, AcknowledgeRpmAlertRequest request, string clinicianUserId, CancellationToken cancellationToken = default)
        {
            var reading = await _context.RpmTelemetryReadings
                .Include(r => r.Patient).ThenInclude(p => p.User)
                .FirstOrDefaultAsync(r => r.Id == readingId, cancellationToken);

            if (reading == null)
            {
                return Result.Failure<RpmReadingResponse>(TelemedicineErrors.ReadingNotFound);
            }

            var user = await _context.Users.FindAsync([clinicianUserId], cancellationToken);

            reading.IsAcknowledgedByClinician = true;
            reading.AcknowledgedByStaffUserId = clinicianUserId;
            reading.AcknowledgedAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(request.ClinicianNotes))
            {
                reading.AlertMessage = $"{reading.AlertMessage} | Acknowledged: {request.ClinicianNotes.Trim()}";
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapReadingToResponse(reading, user?.FullName));
        }

        #endregion

        #region Helpers

        private static (RpmAlertSeverity Severity, string? Message) EvaluateRpmThresholds(RpmDeviceType deviceType, decimal primary, decimal? secondary)
        {
            switch (deviceType)
            {
                case RpmDeviceType.Glucometer:
                case RpmDeviceType.ContinuousGlucoseMonitor:
                    if (primary <= 54m)
                    {
                        return (RpmAlertSeverity.CriticalPanicAlert, $"CRITICAL HYPOGLYCEMIA: Blood glucose {primary} mg/dL. Immediate oral fast-acting carbs or IV dextrose required.");
                    }
                    if (primary >= 300m)
                    {
                        return (RpmAlertSeverity.CriticalPanicAlert, $"CRITICAL HYPERGLYCEMIA: Blood glucose {primary} mg/dL. Risk of DKA/HHS. Immediate clinical evaluation indicated.");
                    }
                    if (primary < 70m || primary > 180m)
                    {
                        return (RpmAlertSeverity.ModerateAlert, $"Abnormal Blood Glucose: {primary} mg/dL outside target range (70-180 mg/dL).");
                    }
                    break;

                case RpmDeviceType.BloodPressureMonitor:
                    var sbp = primary;
                    var dbp = secondary ?? 0m;
                    if (sbp >= 180m || dbp >= 120m)
                    {
                        return (RpmAlertSeverity.CriticalPanicAlert, $"HYPERTENSIVE CRISIS: BP {sbp}/{dbp} mmHg. Check for acute end-organ damage symptoms.");
                    }
                    if (sbp >= 140m || dbp >= 90m)
                    {
                        return (RpmAlertSeverity.ModerateAlert, $"Elevated Blood Pressure: {sbp}/{dbp} mmHg (Stage 2 Hypertension threshold).");
                    }
                    break;

                case RpmDeviceType.PulseOximeter:
                    if (primary < 88m)
                    {
                        return (RpmAlertSeverity.CriticalPanicAlert, $"SEVERE HYPOXEMIA: SpO2 {primary}%. Immediate oxygen therapy and emergency evaluation required.");
                    }
                    if (primary < 94m)
                    {
                        return (RpmAlertSeverity.ModerateAlert, $"Moderate Hypoxemia: SpO2 {primary}% below normal baseline (>94%).");
                    }
                    break;
            }

            return (RpmAlertSeverity.Normal, null);
        }

        private static TelemedicineSessionResponse MapSessionToResponse(TelemedicineSession s)
        {
            return new TelemedicineSessionResponse(
                Id: s.Id,
                SessionCode: s.SessionCode,
                AppointmentId: s.AppointmentId,
                PatientId: s.PatientId,
                PatientName: s.Patient?.User?.FullName,
                DoctorId: s.DoctorId,
                DoctorName: s.Doctor?.FullName ?? s.Doctor?.User?.FullName,
                ScheduledStartTime: s.ScheduledStartTime,
                ActualStartTime: s.ActualStartTime,
                ActualEndTime: s.ActualEndTime,
                DurationMinutes: s.DurationMinutes,
                Status: s.Status,
                Provider: s.Provider,
                RoomUrl: s.RoomUrl,
                MeetingToken: s.MeetingToken,
                InformedConsentObtained: s.InformedConsentObtained,
                ConsentTimestamp: s.ConsentTimestamp,
                DoctorConsultationNotes: s.DoctorConsultationNotes,
                PrescriptionId: s.PrescriptionId,
                IsBilled: s.IsBilled
            );
        }

        private static RpmReadingResponse MapReadingToResponse(RpmTelemetryReading r, string? ackStaffName = null)
        {
            return new RpmReadingResponse(
                Id: r.Id,
                PatientId: r.PatientId,
                PatientName: r.Patient?.User?.FullName,
                DeviceType: r.DeviceType,
                DeviceSerialNumber: r.DeviceSerialNumber,
                RecordedAt: r.RecordedAt,
                PrimaryValue: r.PrimaryValue,
                SecondaryValue: r.SecondaryValue,
                UnitOfMeasure: r.UnitOfMeasure,
                AlertSeverity: r.AlertSeverity,
                AlertMessage: r.AlertMessage,
                IsAcknowledgedByClinician: r.IsAcknowledgedByClinician,
                AcknowledgedByStaffName: ackStaffName ?? r.AcknowledgedByStaffUser?.FullName,
                AcknowledgedAt: r.AcknowledgedAt
            );
        }

        #endregion
    }
}
