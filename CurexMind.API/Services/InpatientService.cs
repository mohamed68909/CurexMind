using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Inpatient;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class InpatientService : IInpatientService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InpatientService> _logger;

        public InpatientService(
            ApplicationDbContext context,
            ILogger<InpatientService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Admission Workflow

        public async Task<Result<InpatientStayResponse>> AdmitPatientAsync(AdmitPatientRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<InpatientStayResponse>(InpatientErrors.PatientNotFound);
            }

            var hasActiveStay = await _context.Stays
                .AnyAsync(s => s.PatientId == request.PatientId && s.Status == StayStatus.Active, cancellationToken);

            if (hasActiveStay)
            {
                return Result.Failure<InpatientStayResponse>(InpatientErrors.ActiveStayExists);
            }

            var bed = await _context.Beds
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == request.BedId, cancellationToken);

            if (bed == null)
            {
                return Result.Failure<InpatientStayResponse>(InpatientErrors.BedNotFound);
            }

            if (bed.Status != BedStatus.Available)
            {
                return Result.Failure<InpatientStayResponse>(InpatientErrors.BedNotAvailable);
            }

            // Lock bed
            bed.Status = BedStatus.Occupied;

            Doctor? doctor = null;
            if (request.AdmittingDoctorId.HasValue)
            {
                doctor = await _context.Doctors
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.Id == request.AdmittingDoctorId.Value, cancellationToken);
            }

            var stay = new Stay
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                BedId = bed.Id,
                AdmittingDoctorId = request.AdmittingDoctorId,
                Department = request.Department.Trim(),
                RoomNumber = bed.Room?.RoomNumber ?? "General",
                BedNumber = bed.BedNumber,
                StayType = StayType.Inpatient,
                Status = StayStatus.Active,
                StartDate = DateTime.UtcNow,
                EstimatedStayDays = request.EstimatedStayDays,
                AdmissionDiagnosis = request.AdmissionDiagnosis.Trim(),
                Notes = request.Notes?.Trim()
            };

            await _context.Stays.AddAsync(stay, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapStayToResponse(stay, patient.User?.FullName, patient.MedicalRecordNumber, doctor?.FullName ?? doctor?.User?.FullName));
        }

        public async Task<Result<InpatientStayResponse>> GetStayByIdAsync(Guid stayId, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.Bed).ThenInclude(b => b!.Room)
                .Include(s => s.AdmittingDoctor).ThenInclude(d => d!.User)
                .Include(s => s.DischargeSummary).ThenInclude(d => d!.DischargedByDoctor)
                .FirstOrDefaultAsync(s => s.Id == stayId, cancellationToken);

            if (stay == null)
            {
                return Result.Failure<InpatientStayResponse>(InpatientErrors.StayNotFound);
            }

            return Result.Success(MapStayToResponse(stay, stay.Patient.User?.FullName, stay.Patient.MedicalRecordNumber, stay.AdmittingDoctor?.FullName ?? stay.AdmittingDoctor?.User?.FullName));
        }

        #endregion

        #region Ward & Bed Occupancy Map

        public async Task<Result<IReadOnlyList<WardBedMapResponse>>> GetWardBedOccupancyMapAsync(Guid? clinicId = null, CancellationToken cancellationToken = default)
        {
            var clinicsQuery = _context.Clinics.AsQueryable();
            if (clinicId.HasValue)
            {
                clinicsQuery = clinicsQuery.Where(c => c.Id == clinicId.Value);
            }

            var clinics = await clinicsQuery
                .Include(c => c.Rooms)
                    .ThenInclude(r => r.Beds)
                .ToListAsync(cancellationToken);

            var activeStays = await _context.Stays
                .Where(s => s.Status == StayStatus.Active && s.BedId.HasValue)
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .ToListAsync(cancellationToken);

            var staysByBed = activeStays.ToDictionary(s => s.BedId!.Value, s => s);

            var responseList = new List<WardBedMapResponse>();

            foreach (var clinic in clinics)
            {
                var roomOverviews = new List<RoomBedOverview>();
                int totalBeds = 0;
                int occupiedBeds = 0;
                int availableBeds = 0;
                int cleaningBeds = 0;
                int maintenanceBeds = 0;

                foreach (var room in clinic.Rooms)
                {
                    var bedOverviews = new List<BedOverview>();

                    foreach (var bed in room.Beds)
                    {
                        totalBeds++;
                        staysByBed.TryGetValue(bed.Id, out var stay);

                        if (bed.Status == BedStatus.Occupied) occupiedBeds++;
                        else if (bed.Status == BedStatus.Available) availableBeds++;
                        else if (bed.Status == BedStatus.Dirty || bed.Status == BedStatus.InCleaning) cleaningBeds++;
                        else if (bed.Status == BedStatus.Maintenance || bed.Status == BedStatus.OutOfService) maintenanceBeds++;

                        bedOverviews.Add(new BedOverview(
                            BedId: bed.Id,
                            BedNumber: bed.BedNumber,
                            Status: bed.Status,
                            DailyRateEGP: bed.DailyRateEGP,
                            CurrentStayId: stay?.Id,
                            CurrentPatientId: stay?.PatientId,
                            CurrentPatientName: stay?.Patient.User?.FullName,
                            CurrentPatientMrn: stay?.Patient.MedicalRecordNumber,
                            AdmittedAt: stay?.StartDate
                        ));
                    }

                    roomOverviews.Add(new RoomBedOverview(
                        RoomId: room.Id,
                        RoomNumber: room.RoomNumber,
                        RoomName: room.Name,
                        RoomType: room.Type,
                        IsActive: room.IsActive,
                        Beds: bedOverviews
                    ));
                }

                responseList.Add(new WardBedMapResponse(
                    ClinicId: clinic.Id,
                    ClinicName: clinic.Name,
                    TotalRooms: clinic.Rooms.Count,
                    TotalBeds: totalBeds,
                    OccupiedBeds: occupiedBeds,
                    AvailableBeds: availableBeds,
                    CleaningBeds: cleaningBeds,
                    MaintenanceBeds: maintenanceBeds,
                    Rooms: roomOverviews
                ));
            }

            return Result.Success<IReadOnlyList<WardBedMapResponse>>(responseList);
        }

        #endregion

        #region Care Rounds & Shift Handover

        public async Task<Result<InpatientRoundNoteResponse>> RecordCareRoundNoteAsync(Guid stayId, string nurseStaffId, CreateInpatientRoundNoteRequest request, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays.FindAsync([stayId], cancellationToken);
            if (stay == null)
            {
                return Result.Failure<InpatientRoundNoteResponse>(InpatientErrors.StayNotFound);
            }

            var nurse = await _context.Users.FindAsync([nurseStaffId], cancellationToken);

            var note = new InpatientRoundNote
            {
                Id = Guid.NewGuid(),
                StayId = stayId,
                ShiftName = request.ShiftName.Trim(),
                PainScore = request.PainScore,
                DietStatus = request.DietStatus?.Trim(),
                MobilityStatus = request.MobilityStatus?.Trim(),
                IvLinesCatheters = request.IvLinesCatheters?.Trim(),
                ProgressNotes = request.ProgressNotes.Trim(),
                NurseStaffId = nurseStaffId,
                RecordedAt = DateTime.UtcNow
            };

            await _context.InpatientRoundNotes.AddAsync(note, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new InpatientRoundNoteResponse(
                Id: note.Id,
                StayId: note.StayId,
                ShiftName: note.ShiftName,
                PainScore: note.PainScore,
                DietStatus: note.DietStatus,
                MobilityStatus: note.MobilityStatus,
                IvLinesCatheters: note.IvLinesCatheters,
                ProgressNotes: note.ProgressNotes,
                NurseStaffId: note.NurseStaffId,
                NurseStaffName: nurse?.FullName,
                RecordedAt: note.RecordedAt
            ));
        }

        public async Task<Result<IReadOnlyList<InpatientRoundNoteResponse>>> GetCareRoundNotesAsync(Guid stayId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Stays.AnyAsync(s => s.Id == stayId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<InpatientRoundNoteResponse>>(InpatientErrors.StayNotFound);
            }

            var notes = await _context.InpatientRoundNotes
                .Where(n => n.StayId == stayId)
                .Include(n => n.NurseStaff)
                .OrderByDescending(n => n.RecordedAt)
                .ToListAsync(cancellationToken);

            var list = notes.Select(n => new InpatientRoundNoteResponse(
                Id: n.Id,
                StayId: n.StayId,
                ShiftName: n.ShiftName,
                PainScore: n.PainScore,
                DietStatus: n.DietStatus,
                MobilityStatus: n.MobilityStatus,
                IvLinesCatheters: n.IvLinesCatheters,
                ProgressNotes: n.ProgressNotes,
                NurseStaffId: n.NurseStaffId,
                NurseStaffName: n.NurseStaff?.FullName,
                RecordedAt: n.RecordedAt
            )).ToList();

            return Result.Success<IReadOnlyList<InpatientRoundNoteResponse>>(list);
        }

        #endregion

        #region Electronic Medication Administration Record (eMAR)

        public async Task<Result<InpatientMarItemResponse>> ScheduleMarItemAsync(Guid stayId, ScheduleMarItemRequest request, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays.FindAsync([stayId], cancellationToken);
            if (stay == null)
            {
                return Result.Failure<InpatientMarItemResponse>(InpatientErrors.StayNotFound);
            }

            var item = new InpatientMarItem
            {
                Id = Guid.NewGuid(),
                StayId = stayId,
                PrescriptionItemId = request.PrescriptionItemId,
                MedicationName = request.MedicationName.Trim(),
                Dosage = request.Dosage.Trim(),
                Route = request.Route,
                ScheduledTime = request.ScheduledTime,
                Status = MarStatus.Scheduled,
                Notes = request.Notes?.Trim()
            };

            await _context.InpatientMarItems.AddAsync(item, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new InpatientMarItemResponse(
                Id: item.Id,
                StayId: item.StayId,
                PrescriptionItemId: item.PrescriptionItemId,
                MedicationName: item.MedicationName,
                Dosage: item.Dosage,
                Route: item.Route,
                ScheduledTime: item.ScheduledTime,
                AdministeredTime: item.AdministeredTime,
                AdministeredByNurseId: item.AdministeredByNurseId,
                AdministeredByNurseName: null,
                Status: item.Status,
                Notes: item.Notes
            ));
        }

        public async Task<Result<InpatientMarItemResponse>> AdministerMarItemAsync(Guid marItemId, string nurseStaffId, AdministerMarItemRequest request, CancellationToken cancellationToken = default)
        {
            var item = await _context.InpatientMarItems
                .Include(i => i.AdministeredByNurse)
                .FirstOrDefaultAsync(i => i.Id == marItemId, cancellationToken);

            if (item == null)
            {
                return Result.Failure<InpatientMarItemResponse>(InpatientErrors.MarItemNotFound);
            }

            var nurse = await _context.Users.FindAsync([nurseStaffId], cancellationToken);

            item.Status = request.Status;
            item.AdministeredTime = DateTime.UtcNow;
            item.AdministeredByNurseId = nurseStaffId;
            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                item.Notes = request.Notes.Trim();
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new InpatientMarItemResponse(
                Id: item.Id,
                StayId: item.StayId,
                PrescriptionItemId: item.PrescriptionItemId,
                MedicationName: item.MedicationName,
                Dosage: item.Dosage,
                Route: item.Route,
                ScheduledTime: item.ScheduledTime,
                AdministeredTime: item.AdministeredTime,
                AdministeredByNurseId: item.AdministeredByNurseId,
                AdministeredByNurseName: nurse?.FullName,
                Status: item.Status,
                Notes: item.Notes
            ));
        }

        public async Task<Result<IReadOnlyList<InpatientMarItemResponse>>> GetMarItemsAsync(Guid stayId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Stays.AnyAsync(s => s.Id == stayId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<InpatientMarItemResponse>>(InpatientErrors.StayNotFound);
            }

            var items = await _context.InpatientMarItems
                .Where(i => i.StayId == stayId)
                .Include(i => i.AdministeredByNurse)
                .OrderBy(i => i.ScheduledTime)
                .ToListAsync(cancellationToken);

            var list = items.Select(i => new InpatientMarItemResponse(
                Id: i.Id,
                StayId: i.StayId,
                PrescriptionItemId: i.PrescriptionItemId,
                MedicationName: i.MedicationName,
                Dosage: i.Dosage,
                Route: i.Route,
                ScheduledTime: i.ScheduledTime,
                AdministeredTime: i.AdministeredTime,
                AdministeredByNurseId: i.AdministeredByNurseId,
                AdministeredByNurseName: i.AdministeredByNurse?.FullName,
                Status: i.Status,
                Notes: i.Notes
            )).ToList();

            return Result.Success<IReadOnlyList<InpatientMarItemResponse>>(list);
        }

        #endregion

        #region Room & Bed Transfer

        public async Task<Result<BedTransferResponse>> TransferBedAsync(Guid stayId, string staffUserId, TransferBedRequest request, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays
                .Include(s => s.Bed).ThenInclude(b => b!.Room)
                .FirstOrDefaultAsync(s => s.Id == stayId, cancellationToken);

            if (stay == null)
            {
                return Result.Failure<BedTransferResponse>(InpatientErrors.StayNotFound);
            }

            if (stay.Status != StayStatus.Active)
            {
                return Result.Failure<BedTransferResponse>(InpatientErrors.StayAlreadyDischarged);
            }

            if (stay.BedId == request.TargetBedId)
            {
                return Result.Failure<BedTransferResponse>(InpatientErrors.SameBedTransfer);
            }

            var targetBed = await _context.Beds
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == request.TargetBedId, cancellationToken);

            if (targetBed == null)
            {
                return Result.Failure<BedTransferResponse>(InpatientErrors.BedNotFound);
            }

            if (targetBed.Status != BedStatus.Available)
            {
                return Result.Failure<BedTransferResponse>(InpatientErrors.BedNotAvailable);
            }

            var staff = await _context.Users.FindAsync([staffUserId], cancellationToken);

            var oldBedId = stay.BedId ?? Guid.Empty;
            var fromRoomBed = $"{stay.RoomNumber}-{stay.BedNumber}";

            // Free and mark old bed dirty
            if (stay.Bed != null)
            {
                stay.Bed.Status = BedStatus.Dirty;
            }

            // Occupy target bed
            targetBed.Status = BedStatus.Occupied;

            // Update Stay
            stay.BedId = targetBed.Id;
            stay.RoomNumber = targetBed.Room?.RoomNumber ?? "General";
            stay.BedNumber = targetBed.BedNumber;

            var transferLog = new BedTransferLog
            {
                Id = Guid.NewGuid(),
                StayId = stayId,
                FromBedId = oldBedId,
                ToBedId = targetBed.Id,
                TransferDate = DateTime.UtcNow,
                TransferReason = request.TransferReason.Trim(),
                TransferredByStaffId = staffUserId
            };

            await _context.BedTransferLogs.AddAsync(transferLog, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new BedTransferResponse(
                Id: transferLog.Id,
                StayId: stayId,
                FromBedId: oldBedId,
                FromRoomBed: fromRoomBed,
                ToBedId: targetBed.Id,
                ToRoomBed: $"{stay.RoomNumber}-{stay.BedNumber}",
                TransferDate: transferLog.TransferDate,
                TransferReason: transferLog.TransferReason,
                TransferredByStaffId: staffUserId,
                TransferredByName: staff?.FullName
            ));
        }

        public async Task<Result<IReadOnlyList<BedTransferResponse>>> GetBedTransferHistoryAsync(Guid stayId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Stays.AnyAsync(s => s.Id == stayId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<BedTransferResponse>>(InpatientErrors.StayNotFound);
            }

            var logs = await _context.BedTransferLogs
                .Where(l => l.StayId == stayId)
                .Include(l => l.FromBed).ThenInclude(b => b!.Room)
                .Include(l => l.ToBed).ThenInclude(b => b!.Room)
                .Include(l => l.TransferredByStaff)
                .OrderByDescending(l => l.TransferDate)
                .ToListAsync(cancellationToken);

            var list = logs.Select(l => new BedTransferResponse(
                Id: l.Id,
                StayId: l.StayId,
                FromBedId: l.FromBedId,
                FromRoomBed: l.FromBed != null ? $"{l.FromBed.Room?.RoomNumber}-{l.FromBed.BedNumber}" : "Previous Bed",
                ToBedId: l.ToBedId,
                ToRoomBed: l.ToBed != null ? $"{l.ToBed.Room?.RoomNumber}-{l.ToBed.BedNumber}" : "New Bed",
                TransferDate: l.TransferDate,
                TransferReason: l.TransferReason,
                TransferredByStaffId: l.TransferredByStaffId,
                TransferredByName: l.TransferredByStaff?.FullName
            )).ToList();

            return Result.Success<IReadOnlyList<BedTransferResponse>>(list);
        }

        #endregion

        #region Bed Housekeeping & Sanitization Lifecycle

        public async Task<Result<bool>> UpdateBedHousekeepingStatusAsync(Guid bedId, UpdateBedHousekeepingRequest request, CancellationToken cancellationToken = default)
        {
            var bed = await _context.Beds.FindAsync([bedId], cancellationToken);
            if (bed == null)
            {
                return Result.Failure<bool>(InpatientErrors.BedNotFound);
            }

            bed.Status = request.Status;
            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                bed.Notes = request.Notes.Trim();
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }

        #endregion

        #region Inpatient Discharge & Summary

        public async Task<Result<DischargeSummaryResponse>> DischargePatientAsync(Guid stayId, string doctorUserId, DischargePatientRequest request, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays
                .Include(s => s.Bed)
                .Include(s => s.DischargeSummary)
                .FirstOrDefaultAsync(s => s.Id == stayId, cancellationToken);

            if (stay == null)
            {
                return Result.Failure<DischargeSummaryResponse>(InpatientErrors.StayNotFound);
            }

            if (stay.Status != StayStatus.Active)
            {
                return Result.Failure<DischargeSummaryResponse>(InpatientErrors.StayAlreadyDischarged);
            }

            var doctor = await _context.Users.FindAsync([doctorUserId], cancellationToken);

            var summary = new DischargeSummary
            {
                Id = Guid.NewGuid(),
                StayId = stayId,
                DischargeDate = DateTime.UtcNow,
                DischargeType = request.DischargeType,
                FinalDiagnosis = request.FinalDiagnosis.Trim(),
                PrimaryIcd10Code = request.PrimaryIcd10Code?.Trim(),
                HospitalCourse = request.HospitalCourse.Trim(),
                DischargeMedications = request.DischargeMedications?.Trim(),
                FollowUpInstructions = request.FollowUpInstructions?.Trim(),
                MedicalClearance = request.MedicalClearance,
                FinancialClearance = request.FinancialClearance,
                NursingClearance = request.NursingClearance,
                DischargedByDoctorId = doctorUserId
            };

            stay.Status = StayStatus.Completed;
            stay.EndDate = DateTime.UtcNow;

            // Release bed and mark dirty for housekeeping
            if (stay.Bed != null)
            {
                stay.Bed.Status = BedStatus.Dirty;
            }

            await _context.DischargeSummaries.AddAsync(summary, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new DischargeSummaryResponse(
                Id: summary.Id,
                StayId: summary.StayId,
                DischargeDate: summary.DischargeDate,
                DischargeType: summary.DischargeType,
                FinalDiagnosis: summary.FinalDiagnosis,
                PrimaryIcd10Code: summary.PrimaryIcd10Code,
                HospitalCourse: summary.HospitalCourse,
                DischargeMedications: summary.DischargeMedications,
                FollowUpInstructions: summary.FollowUpInstructions,
                MedicalClearance: summary.MedicalClearance,
                FinancialClearance: summary.FinancialClearance,
                NursingClearance: summary.NursingClearance,
                DischargedByDoctorId: doctorUserId,
                DischargedByDoctorName: doctor?.FullName
            ));
        }

        #endregion

        #region Helpers

        private static InpatientStayResponse MapStayToResponse(Stay s, string? patientName, string mrn, string? doctorName)
        {
            DischargeSummaryResponse? summaryDto = null;
            if (s.DischargeSummary != null)
            {
                summaryDto = new DischargeSummaryResponse(
                    s.DischargeSummary.Id,
                    s.DischargeSummary.StayId,
                    s.DischargeSummary.DischargeDate,
                    s.DischargeSummary.DischargeType,
                    s.DischargeSummary.FinalDiagnosis,
                    s.DischargeSummary.PrimaryIcd10Code,
                    s.DischargeSummary.HospitalCourse,
                    s.DischargeSummary.DischargeMedications,
                    s.DischargeSummary.FollowUpInstructions,
                    s.DischargeSummary.MedicalClearance,
                    s.DischargeSummary.FinancialClearance,
                    s.DischargeSummary.NursingClearance,
                    s.DischargeSummary.DischargedByDoctorId,
                    s.DischargeSummary.DischargedByDoctor?.FullName
                );
            }

            return new InpatientStayResponse(
                Id: s.Id,
                PatientId: s.PatientId,
                PatientName: patientName ?? "Unknown Patient",
                MedicalRecordNumber: mrn,
                BedId: s.BedId,
                RoomNumber: s.RoomNumber,
                BedNumber: s.BedNumber,
                Department: s.Department,
                AdmittingDoctorId: s.AdmittingDoctorId,
                AdmittingDoctorName: doctorName,
                StayType: s.StayType,
                Status: s.Status,
                StartDate: s.StartDate,
                EndDate: s.EndDate,
                EstimatedStayDays: s.EstimatedStayDays,
                AdmissionDiagnosis: s.AdmissionDiagnosis,
                Notes: s.Notes,
                DischargeSummary: summaryDto
            );
        }

        #endregion
    }
}
