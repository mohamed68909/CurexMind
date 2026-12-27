using CurexMind.API.Abstractions;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Helpers;
using CurexMind.API.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class ReceptionistWorkflowService : IReceptionistWorkflowService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ReceptionistWorkflowService> _logger;

        public ReceptionistWorkflowService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<ReceptionistWorkflowService> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        #region Fast Patient Search

        public async Task<Result<IReadOnlyList<FastPatientSearchResult>>> FastSearchPatientsAsync(string query, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Result.Success<IReadOnlyList<FastPatientSearchResult>>(Array.Empty<FastPatientSearchResult>());
            }

            var rawQuery = query.Trim();
            var normQuery = ArabicSearchHelper.NormalizeArabic(rawQuery);
            var phoneDigits = ArabicSearchHelper.NormalizePhoneNumber(rawQuery);

            // Fetch candidate pool for client-side normalization & scoring
            var candidatePatients = await _context.Patients
                .Include(p => p.User).ThenInclude(u => u!.ProfileImage)
                .Where(p => !p.IsDeleted)
                .Take(200)
                .ToListAsync(cancellationToken);

            var scoredList = new List<FastPatientSearchResult>();

            foreach (var p in candidatePatients)
            {
                var fullName = p.User?.FullName ?? string.Empty;
                var phone = p.User?.PhoneNumber;

                if (ArabicSearchHelper.EvaluateMatch(fullName, phone, p.MedicalRecordNumber, p.NationalId, p.PassportNumber, rawQuery, out double score, out string matchType))
                {
                    var unpaidInvoices = await _context.Invoices
                        .Where(i => i.PatientId == p.PatientId && i.Status != InvoiceStatus.Paid)
                        .ToListAsync(cancellationToken);

                    var totalDue = unpaidInvoices.Sum(i => i.FinalAmountEGP - i.PaidAmountEGP);

                    var nextAppointment = await _context.Appointments
                        .Where(a => a.PatientId == p.PatientId && a.AppointmentDate >= DateTime.UtcNow && a.Status != AppointmentStatus.Cancelled)
                        .Include(a => a.Doctor).ThenInclude(d => d!.User)
                        .OrderBy(a => a.AppointmentDate)
                        .FirstOrDefaultAsync(cancellationToken);

                    scoredList.Add(new FastPatientSearchResult(
                        p.PatientId,
                        p.MedicalRecordNumber,
                        p.User?.FullName ?? "Unknown",
                        p.User?.PhoneNumber ?? string.Empty,
                        p.NationalId,
                        p.PassportNumber,
                        p.Gender,
                        CalculateAge(p.DateOfBirth),
                        p.BloodType,
                        totalDue,
                        nextAppointment?.AppointmentDate,
                        nextAppointment?.Doctor?.FullName ?? nextAppointment?.Doctor?.User?.FullName,
                        p.User?.ProfileImage?.StoredFileName,
                        MatchScore: Math.Round(score, 2),
                        MatchType: matchType
                    ));
                }
            }

            var sortedResults = scoredList
                .OrderByDescending(r => r.MatchScore)
                .ThenBy(r => r.FullName)
                .Take(25)
                .ToList();

            return Result.Success<IReadOnlyList<FastPatientSearchResult>>(sortedResults);
        }

        #endregion

        #region Walk-in Quick Registration

        public async Task<Result<QuickWalkInResponse>> QuickRegisterWalkInPatientAsync(string receptionistUserId, QuickWalkInPatientRequest request, CancellationToken cancellationToken = default)
        {
            var isInMemory = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = isInMemory ? null : await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    // Check duplicate phone
                    var existingUser = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken);
                    ApplicationUser user;

                    if (existingUser != null)
                    {
                        user = existingUser;
                    }
                    else
                    {
                        user = new ApplicationUser
                        {
                            FullName = request.FullName.Trim(),
                            PhoneNumber = request.PhoneNumber.Trim(),
                            UserName = $"walkin_{Guid.NewGuid():N}"[..15],
                            Email = $"walkin_{Guid.NewGuid():N}@walkin.curexmind.local",
                            EmailConfirmed = true
                        };

                        var identityResult = await _userManager.CreateAsync(user);
                        if (!identityResult.Succeeded)
                        {
                            var err = identityResult.Errors.FirstOrDefault()?.Description;
                            return Result.Failure<QuickWalkInResponse>(new Error("User.CreateFailed", err ?? "Failed to create user"));
                        }

                        await _userManager.AddToRoleAsync(user, DefaultRoles.Patient.Name);
                    }

                    // Check existing patient entity
                    var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken);
                    if (patient == null)
                    {
                        var mrn = $"MRN-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}";
                        patient = new Patient
                        {
                            PatientId = Guid.NewGuid(),
                            UserId = user.Id,
                            MedicalRecordNumber = mrn,
                            Gender = request.Gender,
                            DateOfBirth = request.DateOfBirth,
                            NationalId = request.NationalId?.Trim(),
                            PassportNumber = request.PassportNumber?.Trim(),
                            BloodType = request.BloodType,
                            Notes = request.ReasonForVisit?.Trim()
                        };
                        await _context.Patients.AddAsync(patient, cancellationToken);
                    }

                    QueueTokenResponse? tokenResponse = null;
                    Guid? invoiceId = null;

                    // If Target Clinic & Doctor specified, check-in immediately to queue and create invoice
                    if (request.TargetClinicId.HasValue && request.TargetDoctorId.HasValue)
                    {
                        var clinic = await _context.Clinics.FindAsync([request.TargetClinicId.Value], cancellationToken);
                        var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.TargetDoctorId.Value, cancellationToken);

                        if (clinic != null && doctor != null)
                        {
                            var today = DateTime.UtcNow.Date;
                            var maxQueueNum = await _context.PatientQueueEntries
                                .Where(q => q.DoctorId == doctor.Id && q.QueueDate == today)
                                .Select(q => (int?)q.QueueNumber)
                                .MaxAsync(cancellationToken) ?? 0;

                            var queueSeq = maxQueueNum + 1;
                            var queueEntry = new PatientQueueEntry
                            {
                                Id = Guid.NewGuid(),
                                PatientId = patient.PatientId,
                                DoctorId = doctor.Id,
                                ClinicId = clinic.Id,
                                QueueNumber = queueSeq,
                                Status = QueueStatus.Waiting,
                                QueueDate = today,
                                CheckInTime = DateTime.UtcNow,
                                Notes = request.ReasonForVisit?.Trim()
                            };
                            await _context.PatientQueueEntries.AddAsync(queueEntry, cancellationToken);

                            // Estimated wait time
                            var waitingBefore = await _context.PatientQueueEntries
                                .CountAsync(q => q.DoctorId == doctor.Id && q.QueueDate == today && q.Status == QueueStatus.Waiting, cancellationToken);
                            var estWait = waitingBefore * doctor.ConsultationDurationMinutes;

                            var prefix = clinic.Name.Length >= 3 ? clinic.Name[..3].ToUpper() : "Q";
                            var tokenNumber = $"{prefix}-{queueSeq:D3}";

                            var printableSlip = $"=== CUREXMIND MEDICAL CENTER ===\n" +
                                                $"Clinic: {clinic.Name}\n" +
                                                $"Doctor: {doctor.FullName ?? doctor.User?.FullName}\n" +
                                                $"Token #: {tokenNumber} (Queue #{queueSeq})\n" +
                                                $"Patient: {patient.User?.FullName ?? user.FullName} (MRN: {patient.MedicalRecordNumber})\n" +
                                                $"Time: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC\n" +
                                                $"Estimated Wait: ~{estWait} mins\n" +
                                                $"================================";

                            var queueToken = new QueueToken
                            {
                                Id = Guid.NewGuid(),
                                TokenNumber = tokenNumber,
                                SequentialNumber = queueSeq,
                                PatientId = patient.PatientId,
                                DoctorId = doctor.Id,
                                ClinicId = clinic.Id,
                                QueueEntryId = queueEntry.Id,
                                IssuedAt = DateTime.UtcNow,
                                EstimatedWaitMinutes = estWait,
                                Barcode = $"*CXM-{tokenNumber}*",
                                PrintableSlipText = printableSlip
                            };
                            await _context.QueueTokens.AddAsync(queueToken, cancellationToken);

                            tokenResponse = new QueueTokenResponse(
                                queueToken.Id,
                                queueToken.TokenNumber,
                                queueToken.SequentialNumber,
                                patient.PatientId,
                                user.FullName,
                                patient.MedicalRecordNumber,
                                doctor.Id,
                                doctor.FullName ?? doctor.User?.FullName ?? "Unknown",
                                clinic.Id,
                                clinic.Name,
                                queueToken.IssuedAt,
                                queueToken.EstimatedWaitMinutes,
                                queueToken.Barcode,
                                queueToken.PrintableSlipText
                            );

                            // Resolve valid ServiceTypeId ("Consultation") to prevent FK_Invoices_ServiceTypes_ServiceTypeId violation on SQL Server
                            var consultationServiceType = await _context.ServiceTypes
                                .FirstOrDefaultAsync(st => st.Name == "Consultation", cancellationToken)
                                ?? await _context.ServiceTypes.FirstOrDefaultAsync(cancellationToken);

                            if (consultationServiceType == null)
                            {
                                consultationServiceType = new ServiceType
                                {
                                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                                    Name = "Consultation"
                                };
                                await _context.ServiceTypes.AddAsync(consultationServiceType, cancellationToken);
                            }

                            // Auto-generate consultation fee invoice
                            var fee = doctor.Price > 0 ? doctor.Price : 200m;
                            var invoice = new Invoice
                            {
                                Id = Guid.NewGuid(),
                                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}",
                                PatientId = patient.PatientId,
                                DoctorId = doctor.Id,
                                ClinicId = clinic.Id,
                                ServiceTypeId = consultationServiceType.Id,
                                TotalAmountEGP = fee,
                                FinalAmountEGP = fee,
                                PaidAmountEGP = 0,
                                PaymentMethod = "Pending",
                                InvoiceDate = DateTime.UtcNow,
                                Status = InvoiceStatus.Unpaid,
                                VisitDate = DateTime.UtcNow,
                                VisitTime = TimeOnly.FromDateTime(DateTime.UtcNow),
                                Notes = "Walk-in consultation fee"
                            };
                            await _context.Invoices.AddAsync(invoice, cancellationToken);
                            invoiceId = invoice.Id;
                        }
                    }

                    await _context.SaveChangesAsync(cancellationToken);
                    if (transaction != null) await transaction.CommitAsync(cancellationToken);

                    return Result.Success(new QuickWalkInResponse(
                        patient.PatientId,
                        patient.MedicalRecordNumber,
                        user.FullName,
                        user.PhoneNumber!,
                        tokenResponse,
                        invoiceId
                    ));
                }
                catch (Exception ex)
                {
                    if (transaction != null) await transaction.RollbackAsync(cancellationToken);
                    var inner = ex.InnerException?.Message ?? ex.Message;
                    _logger.LogError(ex, "Error in quick walk-in registration: {Error}", inner);
                    return Result.Failure<QuickWalkInResponse>(new Error(
                        "Reception.WalkInFailed",
                        "An unexpected error occurred while registering the walk-in patient.",
                        StatusCodes.Status500InternalServerError));
                }
            });
        }

        #endregion

        #region Appointment Check-In & Token Generation

        public async Task<Result<QueueTokenResponse>> CheckInAppointmentAsync(Guid appointmentId, CheckInAppointmentRequest request, CancellationToken cancellationToken = default)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .Include(a => a.Doctor).ThenInclude(d => d!.User)
                .Include(a => a.Clinic)
                .FirstOrDefaultAsync(a => a.Id == appointmentId, cancellationToken);

            if (appointment == null)
            {
                return Result.Failure<QueueTokenResponse>(ReceptionistErrors.AppointmentNotFound);
            }

            if (appointment.Status == AppointmentStatus.CheckedIn)
            {
                return Result.Failure<QueueTokenResponse>(ReceptionistErrors.AppointmentAlreadyCheckedIn);
            }

            appointment.Status = AppointmentStatus.CheckedIn;

            var today = DateTime.UtcNow.Date;
            var maxQueueNum = await _context.PatientQueueEntries
                .Where(q => q.DoctorId == appointment.DoctorId && q.QueueDate == today)
                .Select(q => (int?)q.QueueNumber)
                .MaxAsync(cancellationToken) ?? 0;

            var queueSeq = maxQueueNum + 1;
            var queueEntry = new PatientQueueEntry
            {
                Id = Guid.NewGuid(),
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                ClinicId = appointment.ClinicId,
                AppointmentId = appointment.Id,
                QueueNumber = queueSeq,
                Status = QueueStatus.Waiting,
                QueueDate = today,
                CheckInTime = DateTime.UtcNow,
                Notes = request.Notes?.Trim()
            };
            await _context.PatientQueueEntries.AddAsync(queueEntry, cancellationToken);

            var waitingBefore = await _context.PatientQueueEntries
                .CountAsync(q => q.DoctorId == appointment.DoctorId && q.QueueDate == today && q.Status == QueueStatus.Waiting, cancellationToken);
            var duration = appointment.Doctor?.ConsultationDurationMinutes ?? 20;
            var estWait = waitingBefore * duration;

            var prefix = appointment.Clinic?.Name.Length >= 3 ? appointment.Clinic.Name[..3].ToUpper() : "Q";
            var tokenNumber = $"{prefix}-{queueSeq:D3}";

            var printableSlip = $"=== CUREXMIND MEDICAL CENTER ===\n" +
                                $"Clinic: {appointment.Clinic?.Name}\n" +
                                $"Doctor: {appointment.Doctor?.FullName ?? appointment.Doctor?.User?.FullName}\n" +
                                $"Token #: {tokenNumber} (Queue #{queueSeq})\n" +
                                $"Patient: {appointment.Patient?.User?.FullName} (MRN: {appointment.Patient?.MedicalRecordNumber})\n" +
                                $"Time: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC\n" +
                                $"Estimated Wait: ~{estWait} mins\n" +
                                $"================================";

            var queueToken = new QueueToken
            {
                Id = Guid.NewGuid(),
                TokenNumber = tokenNumber,
                SequentialNumber = queueSeq,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                ClinicId = appointment.ClinicId,
                AppointmentId = appointment.Id,
                QueueEntryId = queueEntry.Id,
                IssuedAt = DateTime.UtcNow,
                EstimatedWaitMinutes = estWait,
                Barcode = $"*CXM-{tokenNumber}*",
                PrintableSlipText = printableSlip
            };

            await _context.QueueTokens.AddAsync(queueToken, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new QueueTokenResponse(
                queueToken.Id,
                queueToken.TokenNumber,
                queueToken.SequentialNumber,
                appointment.PatientId,
                appointment.Patient?.User?.FullName ?? "Unknown",
                appointment.Patient?.MedicalRecordNumber ?? string.Empty,
                appointment.DoctorId,
                appointment.Doctor?.FullName ?? appointment.Doctor?.User?.FullName ?? "Unknown",
                appointment.ClinicId,
                appointment.Clinic?.Name ?? "Unknown",
                queueToken.IssuedAt,
                queueToken.EstimatedWaitMinutes,
                queueToken.Barcode,
                queueToken.PrintableSlipText
            ));
        }

        #endregion

        #region Doctor Availability Dashboard

        public async Task<Result<IReadOnlyList<ClinicAvailabilityOverview>>> GetDoctorAvailabilityDashboardAsync(CancellationToken cancellationToken = default)
        {
            var clinics = await _context.Clinics.Where(c => c.IsActive).ToListAsync(cancellationToken);
            var today = DateTime.UtcNow.Date;
            var dayOfWeek = DateTime.UtcNow.DayOfWeek;

            var overviewList = new List<ClinicAvailabilityOverview>();

            foreach (var clinic in clinics)
            {
                var doctors = await _context.Doctors
                    .Where(d => d.ClinicId == clinic.Id)
                    .Include(d => d.User)
                    .ToListAsync(cancellationToken);

                var doctorStatuses = new List<DoctorAvailabilityStatus>();

                foreach (var doc in doctors)
                {
                    // Check if doctor is on approved leave today
                    var onLeave = await _context.DoctorLeaves
                        .AnyAsync(l => l.DoctorId == doc.Id && l.IsApproved && l.StartDate <= today && l.EndDate >= today, cancellationToken);

                    // Check active schedule today
                    var schedule = await _context.DoctorSchedules
                        .FirstOrDefaultAsync(s => s.DoctorId == doc.Id && s.ClinicId == clinic.Id && s.DayOfWeek == dayOfWeek && s.IsActive, cancellationToken);

                    var isOnDuty = !onLeave && schedule != null;

                    var nowTime = TimeOnly.FromDateTime(DateTime.UtcNow);
                    var isCurrentlyAvailable = isOnDuty && schedule != null && nowTime >= schedule.StartTime && nowTime <= schedule.EndTime;

                    var waitingCount = await _context.PatientQueueEntries
                        .CountAsync(q => q.DoctorId == doc.Id && q.QueueDate == today && (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Called), cancellationToken);

                    var inConsultCount = await _context.PatientQueueEntries
                        .CountAsync(q => q.DoctorId == doc.Id && q.QueueDate == today && q.Status == QueueStatus.InConsultation, cancellationToken);

                    var completedCount = await _context.PatientQueueEntries
                        .CountAsync(q => q.DoctorId == doc.Id && q.QueueDate == today && q.Status == QueueStatus.Completed, cancellationToken);

                    var estWait = waitingCount * doc.ConsultationDurationMinutes;
                    var shiftHours = schedule != null ? $"{schedule.StartTime:HH\\:mm} - {schedule.EndTime:HH\\:mm}" : "Off-Duty";

                    doctorStatuses.Add(new DoctorAvailabilityStatus(
                        doc.Id,
                        doc.FullName ?? doc.User?.FullName ?? "Unknown",
                        doc.Specialization,
                        clinic.Id,
                        clinic.Name,
                        isOnDuty,
                        isCurrentlyAvailable,
                        shiftHours,
                        waitingCount,
                        inConsultCount,
                        completedCount,
                        estWait,
                        doc.Price
                    ));
                }

                overviewList.Add(new ClinicAvailabilityOverview(
                    clinic.Id,
                    clinic.Name,
                    doctorStatuses.Count(d => d.IsOnDutyToday),
                    doctorStatuses.Sum(d => d.PatientsWaiting),
                    doctorStatuses
                ));
            }

            return Result.Success<IReadOnlyList<ClinicAvailabilityOverview>>(overviewList);
        }

        #endregion

        #region Point-of-Sale Fee Collection

        public async Task<Result<FrontDeskReceiptResponse>> CollectFrontDeskFeeAsync(string receptionistUserId, CollectFrontDeskFeeRequest request, CancellationToken cancellationToken = default)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Patient).ThenInclude(p => p!.User)
                .Include(i => i.Doctor).ThenInclude(d => d!.User)
                .Include(i => i.Clinic)
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

            if (invoice == null)
            {
                return Result.Failure<FrontDeskReceiptResponse>(ReceptionistErrors.InvoiceNotFound);
            }

            var remaining = invoice.FinalAmountEGP - invoice.PaidAmountEGP;
            if (remaining <= 0)
            {
                return Result.Failure<FrontDeskReceiptResponse>(ReceptionistErrors.InvoiceAlreadyPaid);
            }

            if (request.Amount > remaining)
            {
                return Result.Failure<FrontDeskReceiptResponse>(ReceptionistErrors.PaymentExceedsRemaining);
            }

            // Record payment on invoice
            invoice.PaidAmountEGP += request.Amount;
            invoice.PaymentMethod = request.PaymentMethod.ToString();
            if (invoice.PaidAmountEGP >= invoice.FinalAmountEGP)
            {
                invoice.Status = InvoiceStatus.Paid;
            }

            // Update receptionist open shift if available
            var openShift = await _context.CashDrawerShifts
                .FirstOrDefaultAsync(s => s.ReceptionistUserId == receptionistUserId && s.Status == ShiftStatus.Open, cancellationToken);

            if (openShift != null)
            {
                if (request.PaymentMethod == PaymentMethod.Cash)
                {
                    openShift.TotalCashCollected += request.Amount;
                }
                else
                {
                    openShift.TotalCardCollected += request.Amount;
                }
            }

            var cashier = await _context.Users.FindAsync([receptionistUserId], cancellationToken);
            var cashierName = cashier?.FullName ?? "Front Desk Cashier";
            var remainingAfter = invoice.FinalAmountEGP - invoice.PaidAmountEGP;

            var printableReceipt = $"=== CUREXMIND PAYMENT RECEIPT ===\n" +
                                   $"Receipt #: REC-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}\n" +
                                   $"Invoice #: {invoice.InvoiceNumber}\n" +
                                   $"Patient: {invoice.Patient?.User?.FullName} (MRN: {invoice.Patient?.MedicalRecordNumber})\n" +
                                   $"Clinic: {invoice.Clinic?.Name}\n" +
                                   $"Doctor: {invoice.Doctor?.FullName ?? invoice.Doctor?.User?.FullName}\n" +
                                   $"Amount Paid: EGP {request.Amount:F2} ({request.PaymentMethod})\n" +
                                   $"Remaining Balance: EGP {remainingAfter:F2}\n" +
                                   $"Cashier: {cashierName}\n" +
                                   $"Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC\n" +
                                   $"=================================";

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new FrontDeskReceiptResponse(
                PaymentId: Guid.NewGuid(),
                InvoiceId: invoice.Id,
                InvoiceNumber: invoice.InvoiceNumber,
                PatientName: invoice.Patient?.User?.FullName ?? "Unknown",
                MedicalRecordNumber: invoice.Patient?.MedicalRecordNumber ?? string.Empty,
                AmountPaid: request.Amount,
                PaymentMethod: request.PaymentMethod,
                RemainingBalance: remainingAfter,
                PaidAt: DateTime.UtcNow,
                CashierName: cashierName,
                PrintableReceipt: printableReceipt
            ));
        }

        #endregion

        #region No-Show Handling

        public async Task<Result> MarkAppointmentNoShowAsync(Guid appointmentId, string? reason = null, CancellationToken cancellationToken = default)
        {
            var appointment = await _context.Appointments.FindAsync([appointmentId], cancellationToken);
            if (appointment == null)
            {
                return Result.Failure(ReceptionistErrors.AppointmentNotFound);
            }

            appointment.Status = AppointmentStatus.NoShow;
            if (!string.IsNullOrWhiteSpace(reason))
            {
                appointment.Notes = string.IsNullOrWhiteSpace(appointment.Notes)
                    ? $"[No-Show]: {reason.Trim()}"
                    : $"{appointment.Notes}\n[No-Show]: {reason.Trim()}";
            }

            // Also update queue entry if active
            var queueEntry = await _context.PatientQueueEntries
                .FirstOrDefaultAsync(q => q.AppointmentId == appointmentId, cancellationToken);

            if (queueEntry != null)
            {
                queueEntry.Status = QueueStatus.NoShow;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        #endregion

        #region Cash Drawer Shift Management

        public async Task<Result<CashDrawerShiftResponse>> OpenShiftAsync(string receptionistUserId, OpenCashDrawerShiftRequest request, CancellationToken cancellationToken = default)
        {
            var hasActive = await _context.CashDrawerShifts
                .AnyAsync(s => s.ReceptionistUserId == receptionistUserId && s.Status == ShiftStatus.Open, cancellationToken);

            if (hasActive)
            {
                return Result.Failure<CashDrawerShiftResponse>(ReceptionistErrors.ActiveShiftExists);
            }

            var user = await _context.Users.FindAsync([receptionistUserId], cancellationToken);

            var shift = new CashDrawerShift
            {
                Id = Guid.NewGuid(),
                ReceptionistUserId = receptionistUserId,
                OpenedAt = DateTime.UtcNow,
                OpeningBalance = request.OpeningBalance,
                TotalCashCollected = 0,
                TotalCardCollected = 0,
                TotalRefunds = 0,
                Status = ShiftStatus.Open,
                Notes = request.Notes?.Trim()
            };

            await _context.CashDrawerShifts.AddAsync(shift, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapShiftToResponse(shift, user?.FullName));
        }

        public async Task<Result<CashDrawerShiftResponse>> CloseShiftAsync(string receptionistUserId, CloseCashDrawerShiftRequest request, CancellationToken cancellationToken = default)
        {
            var shift = await _context.CashDrawerShifts
                .Include(s => s.ReceptionistUser)
                .FirstOrDefaultAsync(s => s.ReceptionistUserId == receptionistUserId && s.Status == ShiftStatus.Open, cancellationToken);

            if (shift == null)
            {
                return Result.Failure<CashDrawerShiftResponse>(ReceptionistErrors.NoActiveShift);
            }

            shift.ClosedAt = DateTime.UtcNow;
            shift.ActualClosingCash = request.ActualClosingCash;
            shift.Status = ShiftStatus.Closed;
            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                shift.Notes = string.IsNullOrWhiteSpace(shift.Notes)
                    ? request.Notes.Trim()
                    : $"{shift.Notes}\n[Closing Note]: {request.Notes.Trim()}";
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success(MapShiftToResponse(shift, shift.ReceptionistUser?.FullName));
        }

        public async Task<Result<CashDrawerShiftResponse>> GetCurrentShiftAsync(string receptionistUserId, CancellationToken cancellationToken = default)
        {
            var shift = await _context.CashDrawerShifts
                .Include(s => s.ReceptionistUser)
                .OrderByDescending(s => s.OpenedAt)
                .FirstOrDefaultAsync(s => s.ReceptionistUserId == receptionistUserId, cancellationToken);

            if (shift == null)
            {
                return Result.Failure<CashDrawerShiftResponse>(ReceptionistErrors.NoActiveShift);
            }

            return Result.Success(MapShiftToResponse(shift, shift.ReceptionistUser?.FullName));
        }

        #endregion

        #region Helpers

        private static CashDrawerShiftResponse MapShiftToResponse(CashDrawerShift s, string? receptionistName)
        {
            return new CashDrawerShiftResponse(
                s.Id,
                s.ReceptionistUserId ?? string.Empty,
                receptionistName ?? "Unknown Receptionist",
                s.OpenedAt,
                s.ClosedAt,
                s.OpeningBalance,
                s.TotalCashCollected,
                s.TotalCardCollected,
                s.TotalRefunds,
                s.ExpectedClosingCash,
                s.ActualClosingCash,
                s.VarianceAmount,
                s.Status,
                s.Notes
            );
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        #endregion
    }
}
