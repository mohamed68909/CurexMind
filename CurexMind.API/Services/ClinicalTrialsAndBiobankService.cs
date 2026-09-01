using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.ClinicalTrials;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class ClinicalTrialsAndBiobankService : IClinicalTrialsAndBiobankService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClinicalTrialsAndBiobankService> _logger;

        public ClinicalTrialsAndBiobankService(
            ApplicationDbContext context,
            ILogger<ClinicalTrialsAndBiobankService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Protocol & Study Arm Management

        public async Task<Result<ProtocolResponse>> CreateProtocolAsync(CreateProtocolRequest request, CancellationToken cancellationToken = default)
        {
            var piDoctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == request.PrincipalInvestigatorDoctorId, cancellationToken);

            if (piDoctor == null)
            {
                return Result.Failure<ProtocolResponse>(TelemedicineErrors.DoctorNotFound);
            }

            var protocolCode = $"CT-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}";

            var protocol = new ClinicalTrialProtocol
            {
                Id = Guid.CreateVersion7(),
                ProtocolCode = protocolCode,
                Title = request.Title.Trim(),
                Phase = request.Phase,
                PrincipalInvestigatorDoctorId = request.PrincipalInvestigatorDoctorId,
                Status = TrialStatus.Recruiting,
                TargetEnrollment = request.TargetEnrollment,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                EligibilityCriteriaJson = request.EligibilityCriteriaJson?.Trim() ?? string.Empty
            };

            await _context.ClinicalTrialProtocols.AddAsync(protocol, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapProtocolToResponse(protocol, piDoctor.FullName ?? piDoctor.User?.FullName, Array.Empty<TrialStudyArm>()));
        }

        public async Task<Result<IReadOnlyList<ProtocolResponse>>> GetAllProtocolsAsync(CancellationToken cancellationToken = default)
        {
            var protocols = await _context.ClinicalTrialProtocols
                .Include(p => p.PrincipalInvestigatorDoctor).ThenInclude(d => d.User)
                .Include(p => p.StudyArms)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync(cancellationToken);

            var responses = protocols.Select(p => MapProtocolToResponse(
                p,
                p.PrincipalInvestigatorDoctor?.FullName ?? p.PrincipalInvestigatorDoctor?.User?.FullName,
                p.StudyArms.ToList()
            )).ToList();

            return Result.Success<IReadOnlyList<ProtocolResponse>>(responses);
        }

        public async Task<Result<ProtocolResponse>> GetProtocolByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var protocol = await _context.ClinicalTrialProtocols
                .Include(p => p.PrincipalInvestigatorDoctor).ThenInclude(d => d.User)
                .Include(p => p.StudyArms)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (protocol == null)
            {
                return Result.Failure<ProtocolResponse>(ClinicalTrialsErrors.ProtocolNotFound);
            }

            return Result.Success(MapProtocolToResponse(
                protocol,
                protocol.PrincipalInvestigatorDoctor?.FullName ?? protocol.PrincipalInvestigatorDoctor?.User?.FullName,
                protocol.StudyArms.ToList()
            ));
        }

        public async Task<Result<StudyArmResponse>> AddStudyArmAsync(Guid protocolId, AddStudyArmRequest request, CancellationToken cancellationToken = default)
        {
            var protocol = await _context.ClinicalTrialProtocols.FindAsync([protocolId], cancellationToken);
            if (protocol == null)
            {
                return Result.Failure<StudyArmResponse>(ClinicalTrialsErrors.ProtocolNotFound);
            }

            var arm = new TrialStudyArm
            {
                Id = Guid.CreateVersion7(),
                TrialProtocolId = protocolId,
                ArmName = request.ArmName.Trim(),
                Description = request.Description.Trim(),
                TreatmentIntervention = request.TreatmentIntervention.Trim()
            };

            await _context.TrialStudyArms.AddAsync(arm, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new StudyArmResponse(
                Id: arm.Id,
                TrialProtocolId: arm.TrialProtocolId,
                ArmName: arm.ArmName,
                Description: arm.Description,
                TreatmentIntervention: arm.TreatmentIntervention
            ));
        }

        #endregion

        #region Subject Enrollment, e-Consent & Randomization

        public async Task<Result<SubjectEnrollmentResponse>> EnrollSubjectAsync(EnrollSubjectRequest request, CancellationToken cancellationToken = default)
        {
            var protocol = await _context.ClinicalTrialProtocols.FindAsync([request.TrialProtocolId], cancellationToken);
            if (protocol == null)
            {
                return Result.Failure<SubjectEnrollmentResponse>(ClinicalTrialsErrors.ProtocolNotFound);
            }

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<SubjectEnrollmentResponse>(PatientErrors.NotFound);
            }

            var exists = await _context.TrialSubjectEnrollments
                .AnyAsync(s => s.TrialProtocolId == request.TrialProtocolId && s.PatientId == request.PatientId, cancellationToken);

            if (exists)
            {
                return Result.Failure<SubjectEnrollmentResponse>(ClinicalTrialsErrors.PatientAlreadyEnrolled);
            }

            var subjectCode = $"SUBJ-{DateTime.UtcNow:yyMM}-{Random.Shared.Next(1000, 9999)}";

            var subject = new TrialSubjectEnrollment
            {
                Id = Guid.CreateVersion7(),
                TrialProtocolId = request.TrialProtocolId,
                PatientId = request.PatientId,
                SubjectCode = subjectCode,
                Status = SubjectEnrollmentStatus.Enrolled,
                ConsentObtained = request.ConsentObtained,
                ConsentTimestamp = request.ConsentObtained ? DateTime.UtcNow : null,
                EnrolledAt = DateTime.UtcNow
            };

            await _context.TrialSubjectEnrollments.AddAsync(subject, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new SubjectEnrollmentResponse(
                Id: subject.Id,
                TrialProtocolId: subject.TrialProtocolId,
                ProtocolCode: protocol.ProtocolCode,
                PatientId: subject.PatientId,
                PatientName: patient.User?.FullName,
                PatientMrn: patient.MedicalRecordNumber,
                SubjectCode: subject.SubjectCode,
                StudyArmId: null,
                StudyArmName: null,
                Status: subject.Status,
                ConsentObtained: subject.ConsentObtained,
                ConsentTimestamp: subject.ConsentTimestamp,
                EnrolledAt: subject.EnrolledAt
            ));
        }

        public async Task<Result<SubjectEnrollmentResponse>> RandomizeSubjectAsync(Guid subjectId, CancellationToken cancellationToken = default)
        {
            var subject = await _context.TrialSubjectEnrollments
                .Include(s => s.TrialProtocol).ThenInclude(p => p!.StudyArms)
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .FirstOrDefaultAsync(s => s.Id == subjectId, cancellationToken);

            if (subject == null)
            {
                return Result.Failure<SubjectEnrollmentResponse>(ClinicalTrialsErrors.SubjectNotFound);
            }

            var availableArms = subject.TrialProtocol?.StudyArms.ToList();
            if (availableArms == null || availableArms.Count == 0)
            {
                return Result.Failure<SubjectEnrollmentResponse>(ClinicalTrialsErrors.ArmRandomizationFailed);
            }

            // Balanced or Random arm assignment
            var selectedArm = availableArms[Random.Shared.Next(availableArms.Count)];

            subject.StudyArmId = selectedArm.Id;
            subject.Status = SubjectEnrollmentStatus.Randomized;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new SubjectEnrollmentResponse(
                Id: subject.Id,
                TrialProtocolId: subject.TrialProtocolId,
                ProtocolCode: subject.TrialProtocol?.ProtocolCode ?? "-",
                PatientId: subject.PatientId,
                PatientName: subject.Patient?.User?.FullName,
                PatientMrn: subject.Patient?.MedicalRecordNumber,
                SubjectCode: subject.SubjectCode,
                StudyArmId: selectedArm.Id,
                StudyArmName: selectedArm.ArmName,
                Status: subject.Status,
                ConsentObtained: subject.ConsentObtained,
                ConsentTimestamp: subject.ConsentTimestamp,
                EnrolledAt: subject.EnrolledAt
            ));
        }

        public async Task<Result<IReadOnlyList<SubjectEnrollmentResponse>>> GetSubjectsForProtocolAsync(Guid protocolId, CancellationToken cancellationToken = default)
        {
            var protocol = await _context.ClinicalTrialProtocols.FindAsync([protocolId], cancellationToken);
            if (protocol == null)
            {
                return Result.Failure<IReadOnlyList<SubjectEnrollmentResponse>>(ClinicalTrialsErrors.ProtocolNotFound);
            }

            var subjects = await _context.TrialSubjectEnrollments
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.StudyArm)
                .Where(s => s.TrialProtocolId == protocolId)
                .OrderByDescending(s => s.EnrolledAt)
                .ToListAsync(cancellationToken);

            var responses = subjects.Select(s => new SubjectEnrollmentResponse(
                Id: s.Id,
                TrialProtocolId: s.TrialProtocolId,
                ProtocolCode: protocol.ProtocolCode,
                PatientId: s.PatientId,
                PatientName: s.Patient?.User?.FullName,
                PatientMrn: s.Patient?.MedicalRecordNumber,
                SubjectCode: s.SubjectCode,
                StudyArmId: s.StudyArmId,
                StudyArmName: s.StudyArm?.ArmName,
                Status: s.Status,
                ConsentObtained: s.ConsentObtained,
                ConsentTimestamp: s.ConsentTimestamp,
                EnrolledAt: s.EnrolledAt
            )).ToList();

            return Result.Success<IReadOnlyList<SubjectEnrollmentResponse>>(responses);
        }

        #endregion

        #region Adverse Events & Expedited Safety Reporting

        public async Task<Result<AdverseEventResponse>> ReportAdverseEventAsync(ReportAdverseEventRequest request, string staffUserId, CancellationToken cancellationToken = default)
        {
            var protocol = await _context.ClinicalTrialProtocols.FindAsync([request.TrialProtocolId], cancellationToken);
            if (protocol == null)
            {
                return Result.Failure<AdverseEventResponse>(ClinicalTrialsErrors.ProtocolNotFound);
            }

            var subject = await _context.TrialSubjectEnrollments.FindAsync([request.TrialSubjectId], cancellationToken);
            if (subject == null)
            {
                return Result.Failure<AdverseEventResponse>(ClinicalTrialsErrors.SubjectNotFound);
            }

            var staffUser = await _context.Users.FindAsync([staffUserId], cancellationToken);

            var isSerious = request.IsSeriousAdverseEvent ||
                            request.Severity == AdverseEventSeverity.Severe ||
                            request.Severity == AdverseEventSeverity.LifeThreatening ||
                            request.Severity == AdverseEventSeverity.Death;

            var adverseEvent = new TrialAdverseEvent
            {
                Id = Guid.CreateVersion7(),
                TrialProtocolId = request.TrialProtocolId,
                TrialSubjectId = request.TrialSubjectId,
                ReportedByStaffUserId = staffUserId,
                EventDescription = request.EventDescription.Trim(),
                Severity = request.Severity,
                Causality = request.Causality,
                IsSeriousAdverseEvent = isSerious,
                SaeExpeditedReported = isSerious, // Automatically flagged for 24-hr regulatory submission
                ReportedAt = DateTime.UtcNow
            };

            await _context.TrialAdverseEvents.AddAsync(adverseEvent, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            if (isSerious)
            {
                _logger.LogWarning("EXPEDITED SAE ALERT: Serious Adverse Event recorded for Trial {Protocol} / Subject {SubjectCode}: {Desc}",
                    protocol.ProtocolCode, subject.SubjectCode, adverseEvent.EventDescription);
            }

            return Result.Success(new AdverseEventResponse(
                Id: adverseEvent.Id,
                TrialProtocolId: adverseEvent.TrialProtocolId,
                ProtocolCode: protocol.ProtocolCode,
                TrialSubjectId: adverseEvent.TrialSubjectId,
                SubjectCode: subject.SubjectCode,
                ReportedByStaffUserId: adverseEvent.ReportedByStaffUserId,
                ReportedByStaffName: staffUser?.FullName,
                EventDescription: adverseEvent.EventDescription,
                Severity: adverseEvent.Severity,
                Causality: adverseEvent.Causality,
                IsSeriousAdverseEvent: adverseEvent.IsSeriousAdverseEvent,
                SaeExpeditedReported: adverseEvent.SaeExpeditedReported,
                ReportedAt: adverseEvent.ReportedAt
            ));
        }

        public async Task<Result<IReadOnlyList<AdverseEventResponse>>> GetAdverseEventsForProtocolAsync(Guid protocolId, CancellationToken cancellationToken = default)
        {
            var protocol = await _context.ClinicalTrialProtocols.FindAsync([protocolId], cancellationToken);
            if (protocol == null)
            {
                return Result.Failure<IReadOnlyList<AdverseEventResponse>>(ClinicalTrialsErrors.ProtocolNotFound);
            }

            var events = await _context.TrialAdverseEvents
                .Include(e => e.TrialSubject)
                .Include(e => e.ReportedByStaffUser)
                .Where(e => e.TrialProtocolId == protocolId)
                .OrderByDescending(e => e.ReportedAt)
                .ToListAsync(cancellationToken);

            var responses = events.Select(e => new AdverseEventResponse(
                Id: e.Id,
                TrialProtocolId: e.TrialProtocolId,
                ProtocolCode: protocol.ProtocolCode,
                TrialSubjectId: e.TrialSubjectId,
                SubjectCode: e.TrialSubject?.SubjectCode ?? "-",
                ReportedByStaffUserId: e.ReportedByStaffUserId,
                ReportedByStaffName: e.ReportedByStaffUser?.FullName,
                EventDescription: e.EventDescription,
                Severity: e.Severity,
                Causality: e.Causality,
                IsSeriousAdverseEvent: e.IsSeriousAdverseEvent,
                SaeExpeditedReported: e.SaeExpeditedReported,
                ReportedAt: e.ReportedAt
            )).ToList();

            return Result.Success<IReadOnlyList<AdverseEventResponse>>(responses);
        }

        #endregion

        #region Biobank Specimen Registry & Chain of Custody

        public async Task<Result<BioSpecimenResponse>> RegisterBioSpecimenAsync(RegisterBioSpecimenRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<BioSpecimenResponse>(PatientErrors.NotFound);
            }

            string? subjectCode = null;
            if (request.TrialSubjectId.HasValue)
            {
                var subject = await _context.TrialSubjectEnrollments.FindAsync([request.TrialSubjectId.Value], cancellationToken);
                subjectCode = subject?.SubjectCode;
            }

            var barcode = $"BIO-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}";

            var specimen = new BioSpecimenSample
            {
                Id = Guid.CreateVersion7(),
                SpecimenBarcode = barcode,
                PatientId = request.PatientId,
                TrialSubjectId = request.TrialSubjectId,
                SpecimenType = request.SpecimenType,
                VolumeMl = request.VolumeMl,
                FreezerIdentifier = request.FreezerIdentifier.Trim(),
                RackNumber = request.RackNumber.Trim(),
                BoxNumber = request.BoxNumber.Trim(),
                GridCoordinate = request.GridCoordinate.Trim(),
                StorageTemperatureCelsius = request.StorageTemperatureCelsius,
                Status = BioSpecimenStatus.Stored,
                CollectedAt = DateTime.UtcNow
            };

            await _context.BioSpecimenSamples.AddAsync(specimen, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapSpecimenToResponse(specimen, patient.User?.FullName, patient.MedicalRecordNumber, subjectCode, null));
        }

        public async Task<Result<BioSpecimenResponse>> GetBioSpecimenByBarcodeAsync(string barcode, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.BioSpecimenSamples
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.TrialSubject)
                .Include(s => s.CheckedOutByUser)
                .FirstOrDefaultAsync(s => s.SpecimenBarcode == barcode.Trim(), cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<BioSpecimenResponse>(ClinicalTrialsErrors.SpecimenNotFound);
            }

            return Result.Success(MapSpecimenToResponse(
                specimen,
                specimen.Patient?.User?.FullName,
                specimen.Patient?.MedicalRecordNumber,
                specimen.TrialSubject?.SubjectCode,
                specimen.CheckedOutByUser?.FullName
            ));
        }

        public async Task<Result<BioSpecimenResponse>> CheckoutBioSpecimenAsync(Guid specimenId, CheckoutBioSpecimenRequest request, string userId, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.BioSpecimenSamples
                .Include(s => s.Patient).ThenInclude(p => p.User)
                .Include(s => s.TrialSubject)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<BioSpecimenResponse>(ClinicalTrialsErrors.SpecimenNotFound);
            }

            if (specimen.Status != BioSpecimenStatus.Stored)
            {
                return Result.Failure<BioSpecimenResponse>(ClinicalTrialsErrors.SpecimenAlreadyCheckedOut);
            }

            var user = await _context.Users.FindAsync([userId], cancellationToken);

            specimen.Status = BioSpecimenStatus.CheckedOut;
            specimen.CheckedOutByUserId = userId;
            specimen.CheckedOutAt = DateTime.UtcNow;
            specimen.CheckoutReason = request.CheckoutReason.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapSpecimenToResponse(
                specimen,
                specimen.Patient?.User?.FullName,
                specimen.Patient?.MedicalRecordNumber,
                specimen.TrialSubject?.SubjectCode,
                user?.FullName
            ));
        }

        #endregion

        #region Helper Mappers

        private static ProtocolResponse MapProtocolToResponse(ClinicalTrialProtocol p, string? piName, IReadOnlyList<TrialStudyArm> arms)
        {
            var armResponses = arms.Select(a => new StudyArmResponse(
                Id: a.Id,
                TrialProtocolId: a.TrialProtocolId,
                ArmName: a.ArmName,
                Description: a.Description,
                TreatmentIntervention: a.TreatmentIntervention
            )).ToList();

            return new ProtocolResponse(
                Id: p.Id,
                ProtocolCode: p.ProtocolCode,
                Title: p.Title,
                Phase: p.Phase,
                PrincipalInvestigatorDoctorId: p.PrincipalInvestigatorDoctorId,
                PrincipalInvestigatorName: piName,
                Status: p.Status,
                TargetEnrollment: p.TargetEnrollment,
                StartDate: p.StartDate,
                EndDate: p.EndDate,
                EligibilityCriteriaJson: p.EligibilityCriteriaJson,
                StudyArms: armResponses
            );
        }

        private static BioSpecimenResponse MapSpecimenToResponse(
            BioSpecimenSample s,
            string? patientName,
            string? patientMrn,
            string? subjectCode,
            string? checkedOutByName)
        {
            return new BioSpecimenResponse(
                Id: s.Id,
                SpecimenBarcode: s.SpecimenBarcode,
                PatientId: s.PatientId,
                PatientName: patientName,
                PatientMrn: patientMrn,
                TrialSubjectId: s.TrialSubjectId,
                SubjectCode: subjectCode,
                SpecimenType: s.SpecimenType,
                VolumeMl: s.VolumeMl,
                FreezerIdentifier: s.FreezerIdentifier,
                RackNumber: s.RackNumber,
                BoxNumber: s.BoxNumber,
                GridCoordinate: s.GridCoordinate,
                StorageTemperatureCelsius: s.StorageTemperatureCelsius,
                Status: s.Status,
                CollectedAt: s.CollectedAt,
                CheckedOutByUserName: checkedOutByName,
                CheckedOutAt: s.CheckedOutAt,
                CheckoutReason: s.CheckoutReason
            );
        }

        #endregion
    }
}
