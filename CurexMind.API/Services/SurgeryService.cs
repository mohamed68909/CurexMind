using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Surgery;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class SurgeryService : ISurgeryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SurgeryService> _logger;

        public SurgeryService(
            ApplicationDbContext context,
            ILogger<SurgeryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region OR Booking & Conflict Prevention

        public async Task<Result<SurgeryBookingResponse>> BookSurgeryAsync(BookSurgeryRequest request, CancellationToken cancellationToken = default)
        {
            if (request.ScheduledEndTime <= request.ScheduledStartTime)
            {
                return Result.Failure<SurgeryBookingResponse>(SurgeryErrors.InvalidTimeWindow);
            }

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<SurgeryBookingResponse>(InpatientErrors.PatientNotFound);
            }

            var room = await _context.Rooms.FindAsync([request.RoomId], cancellationToken);
            if (room == null)
            {
                return Result.Failure<SurgeryBookingResponse>(InpatientErrors.RoomNotFound);
            }

            var surgeon = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == request.LeadSurgeonId, cancellationToken);

            if (surgeon == null)
            {
                return Result.Failure<SurgeryBookingResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            Doctor? anesthesiologist = null;
            if (request.AnesthesiologistId.HasValue)
            {
                anesthesiologist = await _context.Doctors
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.Id == request.AnesthesiologistId.Value, cancellationToken);
            }

            // Conflict Check 1: OR Theater Room Overlap
            var roomConflict = await _context.SurgeryBookings
                .AnyAsync(b => b.RoomId == request.RoomId
                    && b.Status != SurgeryStatus.Cancelled
                    && request.ScheduledStartTime < b.ScheduledEndTime
                    && request.ScheduledEndTime > b.ScheduledStartTime, cancellationToken);

            if (roomConflict)
            {
                return Result.Failure<SurgeryBookingResponse>(SurgeryErrors.TheaterConflict);
            }

            // Conflict Check 2: Lead Surgeon Overlap
            var surgeonConflict = await _context.SurgeryBookings
                .AnyAsync(b => b.LeadSurgeonId == request.LeadSurgeonId
                    && b.Status != SurgeryStatus.Cancelled
                    && request.ScheduledStartTime < b.ScheduledEndTime
                    && request.ScheduledEndTime > b.ScheduledStartTime, cancellationToken);

            if (surgeonConflict)
            {
                return Result.Failure<SurgeryBookingResponse>(SurgeryErrors.SurgeonConflict);
            }

            var booking = new SurgeryBooking
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                RoomId = request.RoomId,
                LeadSurgeonId = request.LeadSurgeonId,
                AnesthesiologistId = request.AnesthesiologistId,
                ScheduledStartTime = request.ScheduledStartTime,
                ScheduledEndTime = request.ScheduledEndTime,
                ProcedureName = request.ProcedureName.Trim(),
                SurgeryType = request.SurgeryType,
                Status = SurgeryStatus.Scheduled,
                Notes = request.Notes?.Trim()
            };

            await _context.SurgeryBookings.AddAsync(booking, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapBookingToResponse(booking, patient.User?.FullName, patient.MedicalRecordNumber, room.RoomNumber, room.Name, surgeon.FullName ?? surgeon.User?.FullName, anesthesiologist?.FullName ?? anesthesiologist?.User?.FullName));
        }

        public async Task<Result<SurgeryBookingResponse>> GetSurgeryBookingByIdAsync(Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.Patient).ThenInclude(p => p!.User)
                .Include(b => b.Room)
                .Include(b => b.LeadSurgeon).ThenInclude(d => d!.User)
                .Include(b => b.Anesthesiologist).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<SurgeryBookingResponse>(SurgeryErrors.SurgeryNotFound);
            }

            return Result.Success(MapBookingToResponse(
                booking,
                booking.Patient?.User?.FullName,
                booking.Patient?.MedicalRecordNumber ?? string.Empty,
                booking.Room?.RoomNumber ?? string.Empty,
                booking.Room?.Name ?? string.Empty,
                booking.LeadSurgeon?.FullName ?? booking.LeadSurgeon?.User?.FullName ?? "Unknown Surgeon",
                booking.Anesthesiologist?.FullName ?? booking.Anesthesiologist?.User?.FullName
            ));
        }

        public async Task<Result<IReadOnlyList<OrTheaterScheduleResponse>>> GetOrTheaterSchedulesAsync(DateTime? date = null, Guid? roomId = null, CancellationToken cancellationToken = default)
        {
            var targetDate = (date ?? DateTime.UtcNow).Date;
            var nextDate = targetDate.AddDays(1);

            var roomsQuery = _context.Rooms.AsQueryable();
            if (roomId.HasValue)
            {
                roomsQuery = roomsQuery.Where(r => r.Id == roomId.Value);
            }

            var rooms = await roomsQuery.ToListAsync(cancellationToken);

            var bookings = await _context.SurgeryBookings
                .Where(b => b.ScheduledStartTime >= targetDate && b.ScheduledStartTime < nextDate && b.Status != SurgeryStatus.Cancelled)
                .Include(b => b.Patient).ThenInclude(p => p!.User)
                .Include(b => b.Room)
                .Include(b => b.LeadSurgeon).ThenInclude(d => d!.User)
                .Include(b => b.Anesthesiologist).ThenInclude(d => d!.User)
                .OrderBy(b => b.ScheduledStartTime)
                .ToListAsync(cancellationToken);

            var bookingsByRoom = bookings.GroupBy(b => b.RoomId).ToDictionary(g => g.Key, g => g.ToList());

            var responseList = rooms.Select(r => new OrTheaterScheduleResponse(
                RoomId: r.Id,
                RoomNumber: r.RoomNumber,
                RoomName: r.Name,
                Date: targetDate,
                ScheduledSurgeries: bookingsByRoom.TryGetValue(r.Id, out var bList)
                    ? bList.Select(b => MapBookingToResponse(
                        b,
                        b.Patient?.User?.FullName,
                        b.Patient?.MedicalRecordNumber ?? string.Empty,
                        r.RoomNumber,
                        r.Name,
                        b.LeadSurgeon?.FullName ?? b.LeadSurgeon?.User?.FullName ?? "Unknown",
                        b.Anesthesiologist?.FullName ?? b.Anesthesiologist?.User?.FullName
                    )).ToList()
                    : new List<SurgeryBookingResponse>()
            )).ToList();

            return Result.Success<IReadOnlyList<OrTheaterScheduleResponse>>(responseList);
        }

        #endregion

        #region Pre-Operative Assessment & Anesthesia Evaluation

        public async Task<Result<PreOpEvaluationResponse>> RecordPreOpEvaluationAsync(Guid surgeryBookingId, string doctorUserId, CreatePreOpEvaluationRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.PreOpEvaluation)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<PreOpEvaluationResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var doctor = await _context.Users.FindAsync([doctorUserId], cancellationToken);

            var eval = booking.PreOpEvaluation ?? new PreOpEvaluation { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId };

            eval.AsaScore = request.AsaScore;
            eval.MallampatiScore = request.MallampatiScore;
            eval.NpoStatusHours = request.NpoStatusHours;
            eval.AirwayNotes = request.AirwayNotes?.Trim();
            eval.AnesthesiaPlan = request.AnesthesiaPlan;
            eval.CardiacPulmonaryRisk = request.CardiacPulmonaryRisk?.Trim();
            eval.IsClearedForSurgery = request.IsClearedForSurgery;
            eval.PreOpNotes = request.PreOpNotes?.Trim();
            eval.EvaluatedByDoctorId = doctorUserId;
            eval.EvaluatedAt = DateTime.UtcNow;

            if (booking.PreOpEvaluation == null)
            {
                await _context.PreOpEvaluations.AddAsync(eval, cancellationToken);
            }

            if (request.IsClearedForSurgery && booking.Status == SurgeryStatus.Scheduled)
            {
                booking.Status = SurgeryStatus.PreOpChecked;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PreOpEvaluationResponse(
                Id: eval.Id,
                SurgeryBookingId: eval.SurgeryBookingId,
                AsaScore: eval.AsaScore,
                MallampatiScore: eval.MallampatiScore,
                NpoStatusHours: eval.NpoStatusHours,
                AirwayNotes: eval.AirwayNotes,
                AnesthesiaPlan: eval.AnesthesiaPlan,
                CardiacPulmonaryRisk: eval.CardiacPulmonaryRisk,
                IsClearedForSurgery: eval.IsClearedForSurgery,
                PreOpNotes: eval.PreOpNotes,
                EvaluatedByDoctorId: doctorUserId,
                EvaluatedByDoctorName: doctor?.FullName,
                EvaluatedAt: eval.EvaluatedAt
            ));
        }

        public async Task<Result<PreOpEvaluationResponse>> GetPreOpEvaluationAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default)
        {
            var eval = await _context.PreOpEvaluations
                .Include(e => e.EvaluatedByDoctor)
                .FirstOrDefaultAsync(e => e.SurgeryBookingId == surgeryBookingId, cancellationToken);

            if (eval == null)
            {
                return Result.Failure<PreOpEvaluationResponse>(SurgeryErrors.SurgeryNotFound);
            }

            return Result.Success(new PreOpEvaluationResponse(
                Id: eval.Id,
                SurgeryBookingId: eval.SurgeryBookingId,
                AsaScore: eval.AsaScore,
                MallampatiScore: eval.MallampatiScore,
                NpoStatusHours: eval.NpoStatusHours,
                AirwayNotes: eval.AirwayNotes,
                AnesthesiaPlan: eval.AnesthesiaPlan,
                CardiacPulmonaryRisk: eval.CardiacPulmonaryRisk,
                IsClearedForSurgery: eval.IsClearedForSurgery,
                PreOpNotes: eval.PreOpNotes,
                EvaluatedByDoctorId: eval.EvaluatedByDoctorId,
                EvaluatedByDoctorName: eval.EvaluatedByDoctor?.FullName,
                EvaluatedAt: eval.EvaluatedAt
            ));
        }

        #endregion

        #region WHO Surgical Safety Checklist

        public async Task<Result<SurgicalSafetyChecklistResponse>> ExecuteSignInChecklistAsync(Guid surgeryBookingId, string nurseUserId, ExecuteSignInChecklistRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.SafetyChecklist)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<SurgicalSafetyChecklistResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var checklist = booking.SafetyChecklist ?? new SurgicalSafetyChecklist { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId };

            checklist.SignInCompleted = true;
            checklist.SignInCompletedAt = DateTime.UtcNow;
            checklist.SignInNurseId = nurseUserId;
            checklist.SignInNotes = request.Notes?.Trim();

            if (booking.SafetyChecklist == null)
            {
                await _context.SurgicalSafetyChecklists.AddAsync(checklist, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetSafetyChecklistAsync(surgeryBookingId, cancellationToken);
        }

        public async Task<Result<SurgicalSafetyChecklistResponse>> ExecuteTimeOutChecklistAsync(Guid surgeryBookingId, string nurseUserId, ExecuteTimeOutChecklistRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.SafetyChecklist)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<SurgicalSafetyChecklistResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var checklist = booking.SafetyChecklist ?? new SurgicalSafetyChecklist { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId };

            checklist.TimeOutCompleted = true;
            checklist.TimeOutCompletedAt = DateTime.UtcNow;
            checklist.TimeOutNurseId = nurseUserId;
            checklist.AntibioticProphylaxisGiven = request.AntibioticProphylaxisGiven;
            checklist.TimeOutNotes = request.Notes?.Trim();

            booking.Status = SurgeryStatus.InTheater;

            if (booking.SafetyChecklist == null)
            {
                await _context.SurgicalSafetyChecklists.AddAsync(checklist, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetSafetyChecklistAsync(surgeryBookingId, cancellationToken);
        }

        public async Task<Result<SurgicalSafetyChecklistResponse>> ExecuteSignOutChecklistAsync(Guid surgeryBookingId, string nurseUserId, ExecuteSignOutChecklistRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.SafetyChecklist)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<SurgicalSafetyChecklistResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var checklist = booking.SafetyChecklist ?? new SurgicalSafetyChecklist { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId };

            checklist.SignOutCompleted = true;
            checklist.SignOutCompletedAt = DateTime.UtcNow;
            checklist.SignOutNurseId = nurseUserId;
            checklist.SpongesNeedleCountsCorrect = request.SpongesNeedleCountsCorrect;
            checklist.SpecimensLabeled = request.SpecimensLabeled;
            checklist.SignOutNotes = request.Notes?.Trim();

            booking.Status = SurgeryStatus.InPACU;

            if (booking.SafetyChecklist == null)
            {
                await _context.SurgicalSafetyChecklists.AddAsync(checklist, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetSafetyChecklistAsync(surgeryBookingId, cancellationToken);
        }

        public async Task<Result<SurgicalSafetyChecklistResponse>> GetSafetyChecklistAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default)
        {
            var cl = await _context.SurgicalSafetyChecklists
                .Include(c => c.SignInNurse)
                .Include(c => c.TimeOutNurse)
                .Include(c => c.SignOutNurse)
                .FirstOrDefaultAsync(c => c.SurgeryBookingId == surgeryBookingId, cancellationToken);

            if (cl == null)
            {
                return Result.Success(new SurgicalSafetyChecklistResponse(
                    Guid.Empty, surgeryBookingId, false, null, null, null, false, null, null, false, null, false, null, null, false, false, null
                ));
            }

            return Result.Success(new SurgicalSafetyChecklistResponse(
                Id: cl.Id,
                SurgeryBookingId: cl.SurgeryBookingId,
                SignInCompleted: cl.SignInCompleted,
                SignInCompletedAt: cl.SignInCompletedAt,
                SignInNurseName: cl.SignInNurse?.FullName,
                SignInNotes: cl.SignInNotes,
                TimeOutCompleted: cl.TimeOutCompleted,
                TimeOutCompletedAt: cl.TimeOutCompletedAt,
                TimeOutNurseName: cl.TimeOutNurse?.FullName,
                AntibioticProphylaxisGiven: cl.AntibioticProphylaxisGiven,
                TimeOutNotes: cl.TimeOutNotes,
                SignOutCompleted: cl.SignOutCompleted,
                SignOutCompletedAt: cl.SignOutCompletedAt,
                SignOutNurseName: cl.SignOutNurse?.FullName,
                SpongesNeedleCountsCorrect: cl.SpongesNeedleCountsCorrect,
                SpecimensLabeled: cl.SpecimensLabeled,
                SignOutNotes: cl.SignOutNotes
            ));
        }

        #endregion

        #region Intra-Operative Surgical Log

        public async Task<Result<IntraOpLogResponse>> RecordIntraOpLogAsync(Guid surgeryBookingId, CreateIntraOpLogRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.IntraOpLog)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<IntraOpLogResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var scrubNurse = request.ScrubNurseId != null ? await _context.Users.FindAsync([request.ScrubNurseId], cancellationToken) : null;
            var circNurse = request.CirculatingNurseId != null ? await _context.Users.FindAsync([request.CirculatingNurseId], cancellationToken) : null;

            var log = booking.IntraOpLog ?? new IntraOpLog { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId };

            log.IncisionTime = request.IncisionTime;
            log.ClosureTime = request.ClosureTime;
            log.EstimatedBloodLossMl = request.EstimatedBloodLossMl;
            log.UrineOutputMl = request.UrineOutputMl;
            log.FluidsAdministeredMl = request.FluidsAdministeredMl;
            log.SurgicalFindings = request.SurgicalFindings.Trim();
            log.Complications = request.Complications?.Trim();
            log.ScrubNurseId = request.ScrubNurseId;
            log.CirculatingNurseId = request.CirculatingNurseId;
            log.RecordedAt = DateTime.UtcNow;

            if (booking.IntraOpLog == null)
            {
                await _context.IntraOpLogs.AddAsync(log, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new IntraOpLogResponse(
                Id: log.Id,
                SurgeryBookingId: log.SurgeryBookingId,
                IncisionTime: log.IncisionTime,
                ClosureTime: log.ClosureTime,
                EstimatedBloodLossMl: log.EstimatedBloodLossMl,
                UrineOutputMl: log.UrineOutputMl,
                FluidsAdministeredMl: log.FluidsAdministeredMl,
                SurgicalFindings: log.SurgicalFindings,
                Complications: log.Complications,
                ScrubNurseName: scrubNurse?.FullName,
                CirculatingNurseName: circNurse?.FullName,
                RecordedAt: log.RecordedAt
            ));
        }

        public async Task<Result<IntraOpLogResponse>> GetIntraOpLogAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default)
        {
            var log = await _context.IntraOpLogs
                .Include(l => l.ScrubNurse)
                .Include(l => l.CirculatingNurse)
                .FirstOrDefaultAsync(l => l.SurgeryBookingId == surgeryBookingId, cancellationToken);

            if (log == null)
            {
                return Result.Failure<IntraOpLogResponse>(SurgeryErrors.SurgeryNotFound);
            }

            return Result.Success(new IntraOpLogResponse(
                Id: log.Id,
                SurgeryBookingId: log.SurgeryBookingId,
                IncisionTime: log.IncisionTime,
                ClosureTime: log.ClosureTime,
                EstimatedBloodLossMl: log.EstimatedBloodLossMl,
                UrineOutputMl: log.UrineOutputMl,
                FluidsAdministeredMl: log.FluidsAdministeredMl,
                SurgicalFindings: log.SurgicalFindings,
                Complications: log.Complications,
                ScrubNurseName: log.ScrubNurse?.FullName,
                CirculatingNurseName: log.CirculatingNurse?.FullName,
                RecordedAt: log.RecordedAt
            ));
        }

        #endregion

        #region Post-Anesthesia Care Unit (PACU) & Aldrete Scoring

        public async Task<Result<PacuRecordResponse>> RecordPacuRecoveryAsync(Guid surgeryBookingId, string nurseUserId, CreatePacuRecordRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.PacuRecord)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<PacuRecordResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var nurse = await _context.Users.FindAsync([nurseUserId], cancellationToken);

            var pacu = booking.PacuRecord ?? new PacuRecord { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId, AdmissionTime = DateTime.UtcNow };

            pacu.ActivityScore = request.ActivityScore;
            pacu.RespirationScore = request.RespirationScore;
            pacu.CirculationScore = request.CirculationScore;
            pacu.ConsciousnessScore = request.ConsciousnessScore;
            pacu.O2SaturationScore = request.O2SaturationScore;
            pacu.DischargeDestination = request.DischargeDestination;
            pacu.NurseNotes = request.NurseNotes?.Trim();
            pacu.PacuNurseId = nurseUserId;

            if (pacu.IsDischargeCriteriaMet)
            {
                pacu.DischargeTime = DateTime.UtcNow;
            }

            if (booking.PacuRecord == null)
            {
                await _context.PacuRecords.AddAsync(pacu, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PacuRecordResponse(
                Id: pacu.Id,
                SurgeryBookingId: pacu.SurgeryBookingId,
                AdmissionTime: pacu.AdmissionTime,
                DischargeTime: pacu.DischargeTime,
                ActivityScore: pacu.ActivityScore,
                RespirationScore: pacu.RespirationScore,
                CirculationScore: pacu.CirculationScore,
                ConsciousnessScore: pacu.ConsciousnessScore,
                O2SaturationScore: pacu.O2SaturationScore,
                TotalAldreteScore: pacu.TotalAldreteScore,
                IsDischargeCriteriaMet: pacu.IsDischargeCriteriaMet,
                DischargeDestination: pacu.DischargeDestination,
                NurseNotes: pacu.NurseNotes,
                PacuNurseName: nurse?.FullName
            ));
        }

        public async Task<Result<PacuRecordResponse>> GetPacuRecordAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default)
        {
            var pacu = await _context.PacuRecords
                .Include(p => p.PacuNurse)
                .FirstOrDefaultAsync(p => p.SurgeryBookingId == surgeryBookingId, cancellationToken);

            if (pacu == null)
            {
                return Result.Failure<PacuRecordResponse>(SurgeryErrors.SurgeryNotFound);
            }

            return Result.Success(new PacuRecordResponse(
                Id: pacu.Id,
                SurgeryBookingId: pacu.SurgeryBookingId,
                AdmissionTime: pacu.AdmissionTime,
                DischargeTime: pacu.DischargeTime,
                ActivityScore: pacu.ActivityScore,
                RespirationScore: pacu.RespirationScore,
                CirculationScore: pacu.CirculationScore,
                ConsciousnessScore: pacu.ConsciousnessScore,
                O2SaturationScore: pacu.O2SaturationScore,
                TotalAldreteScore: pacu.TotalAldreteScore,
                IsDischargeCriteriaMet: pacu.IsDischargeCriteriaMet,
                DischargeDestination: pacu.DischargeDestination,
                NurseNotes: pacu.NurseNotes,
                PacuNurseName: pacu.PacuNurse?.FullName
            ));
        }

        #endregion

        #region Operative Report & Post-op Orders

        public async Task<Result<OperativeReportResponse>> RecordOperativeReportAsync(Guid surgeryBookingId, string doctorUserId, CreateOperativeReportRequest request, CancellationToken cancellationToken = default)
        {
            var booking = await _context.SurgeryBookings
                .Include(b => b.OperativeReport)
                .FirstOrDefaultAsync(b => b.Id == surgeryBookingId, cancellationToken);

            if (booking == null)
            {
                return Result.Failure<OperativeReportResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var doctor = await _context.Users.FindAsync([doctorUserId], cancellationToken);

            var report = booking.OperativeReport ?? new OperativeReport { Id = Guid.NewGuid(), SurgeryBookingId = surgeryBookingId };

            report.PreOpDiagnosis = request.PreOpDiagnosis.Trim();
            report.PostOpDiagnosis = request.PostOpDiagnosis.Trim();
            report.ProcedureDescription = request.ProcedureDescription.Trim();
            report.DvtProphylaxisOrders = request.DvtProphylaxisOrders?.Trim();
            report.PostOpAnalgesiaOrders = request.PostOpAnalgesiaOrders?.Trim();
            report.WoundCareOrders = request.WoundCareOrders?.Trim();
            report.DietOrders = request.DietOrders?.Trim();
            report.ActivityOrders = request.ActivityOrders?.Trim();
            report.ReportedByDoctorId = doctorUserId;
            report.ReportedAt = DateTime.UtcNow;

            booking.Status = SurgeryStatus.Completed;

            if (booking.OperativeReport == null)
            {
                await _context.OperativeReports.AddAsync(report, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new OperativeReportResponse(
                Id: report.Id,
                SurgeryBookingId: report.SurgeryBookingId,
                PreOpDiagnosis: report.PreOpDiagnosis,
                PostOpDiagnosis: report.PostOpDiagnosis,
                ProcedureDescription: report.ProcedureDescription,
                DvtProphylaxisOrders: report.DvtProphylaxisOrders,
                PostOpAnalgesiaOrders: report.PostOpAnalgesiaOrders,
                WoundCareOrders: report.WoundCareOrders,
                DietOrders: report.DietOrders,
                ActivityOrders: report.ActivityOrders,
                ReportedByDoctorName: doctor?.FullName,
                ReportedAt: report.ReportedAt
            ));
        }

        public async Task<Result<OperativeReportResponse>> GetOperativeReportAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default)
        {
            var report = await _context.OperativeReports
                .Include(r => r.ReportedByDoctor)
                .FirstOrDefaultAsync(r => r.SurgeryBookingId == surgeryBookingId, cancellationToken);

            if (report == null)
            {
                return Result.Failure<OperativeReportResponse>(SurgeryErrors.SurgeryNotFound);
            }

            return Result.Success(new OperativeReportResponse(
                Id: report.Id,
                SurgeryBookingId: report.SurgeryBookingId,
                PreOpDiagnosis: report.PreOpDiagnosis,
                PostOpDiagnosis: report.PostOpDiagnosis,
                ProcedureDescription: report.ProcedureDescription,
                DvtProphylaxisOrders: report.DvtProphylaxisOrders,
                PostOpAnalgesiaOrders: report.PostOpAnalgesiaOrders,
                WoundCareOrders: report.WoundCareOrders,
                DietOrders: report.DietOrders,
                ActivityOrders: report.ActivityOrders,
                ReportedByDoctorName: report.ReportedByDoctor?.FullName,
                ReportedAt: report.ReportedAt
            ));
        }

        #endregion

        #region Surgical Consumables & Implants

        public async Task<Result<SurgicalConsumableResponse>> AddSurgicalConsumableAsync(Guid surgeryBookingId, AddSurgicalConsumableRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.SurgeryBookings.AnyAsync(b => b.Id == surgeryBookingId, cancellationToken))
            {
                return Result.Failure<SurgicalConsumableResponse>(SurgeryErrors.SurgeryNotFound);
            }

            var item = new SurgicalConsumableItem
            {
                Id = Guid.NewGuid(),
                SurgeryBookingId = surgeryBookingId,
                ItemName = request.ItemName.Trim(),
                Category = request.Category,
                LotSerialNumber = request.LotSerialNumber?.Trim(),
                ExpiryDate = request.ExpiryDate,
                QuantityUsed = request.QuantityUsed,
                UnitCostEGP = request.UnitCostEGP,
                SterilityVerified = request.SterilityVerified,
                Notes = request.Notes?.Trim()
            };

            await _context.SurgicalConsumableItems.AddAsync(item, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new SurgicalConsumableResponse(
                Id: item.Id,
                SurgeryBookingId: item.SurgeryBookingId,
                ItemName: item.ItemName,
                Category: item.Category,
                LotSerialNumber: item.LotSerialNumber,
                ExpiryDate: item.ExpiryDate,
                QuantityUsed: item.QuantityUsed,
                UnitCostEGP: item.UnitCostEGP,
                TotalCostEGP: item.QuantityUsed * item.UnitCostEGP,
                SterilityVerified: item.SterilityVerified,
                Notes: item.Notes
            ));
        }

        public async Task<Result<IReadOnlyList<SurgicalConsumableResponse>>> GetSurgicalConsumablesAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default)
        {
            if (!await _context.SurgeryBookings.AnyAsync(b => b.Id == surgeryBookingId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<SurgicalConsumableResponse>>(SurgeryErrors.SurgeryNotFound);
            }

            var items = await _context.SurgicalConsumableItems
                .Where(i => i.SurgeryBookingId == surgeryBookingId)
                .OrderBy(i => i.Category)
                .ThenBy(i => i.ItemName)
                .ToListAsync(cancellationToken);

            var list = items.Select(i => new SurgicalConsumableResponse(
                Id: i.Id,
                SurgeryBookingId: i.SurgeryBookingId,
                ItemName: i.ItemName,
                Category: i.Category,
                LotSerialNumber: i.LotSerialNumber,
                ExpiryDate: i.ExpiryDate,
                QuantityUsed: i.QuantityUsed,
                UnitCostEGP: i.UnitCostEGP,
                TotalCostEGP: i.QuantityUsed * i.UnitCostEGP,
                SterilityVerified: i.SterilityVerified,
                Notes: i.Notes
            )).ToList();

            return Result.Success<IReadOnlyList<SurgicalConsumableResponse>>(list);
        }

        #endregion

        #region Private Helpers

        private static SurgeryBookingResponse MapBookingToResponse(SurgeryBooking b, string? patientName, string mrn, string roomNumber, string roomName, string surgeonName, string? anesthesiologistName)
        {
            return new SurgeryBookingResponse(
                Id: b.Id,
                PatientId: b.PatientId,
                PatientName: patientName ?? "Unknown Patient",
                MedicalRecordNumber: mrn,
                RoomId: b.RoomId,
                RoomNumber: roomNumber,
                RoomName: roomName,
                LeadSurgeonId: b.LeadSurgeonId,
                LeadSurgeonName: surgeonName,
                AnesthesiologistId: b.AnesthesiologistId,
                AnesthesiologistName: anesthesiologistName,
                ScheduledStartTime: b.ScheduledStartTime,
                ScheduledEndTime: b.ScheduledEndTime,
                ProcedureName: b.ProcedureName,
                SurgeryType: b.SurgeryType,
                Status: b.Status,
                Notes: b.Notes
            );
        }

        #endregion
    }
}
