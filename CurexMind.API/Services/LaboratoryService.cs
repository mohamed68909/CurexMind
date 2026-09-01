using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Laboratory;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class LaboratoryService : ILaboratoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LaboratoryService> _logger;

        public LaboratoryService(
            ApplicationDbContext context,
            ILogger<LaboratoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Specimen Accessioning, Collection, Reception & Worklists

        public async Task<Result<LabSpecimenResponse>> CollectSpecimenAsync(string staffUserId, CollectSpecimenRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<LabSpecimenResponse>(InpatientErrors.PatientNotFound);
            }

            var staffUser = await _context.Users.FindAsync([staffUserId], cancellationToken);

            var monthPrefix = $"LAB-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.LabSpecimens
                .IgnoreQueryFilters()
                .CountAsync(s => s.AccessionNumber.StartsWith(monthPrefix), cancellationToken);

            var accessionNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";

            var specimen = new LabSpecimen
            {
                Id = Guid.CreateVersion7(),
                AccessionNumber = accessionNumber,
                PatientId = request.PatientId,
                DiagnosticOrderId = request.DiagnosticOrderId,
                SpecimenType = request.SpecimenType,
                CollectionTube = request.CollectionTube.Trim(),
                CollectedAt = DateTime.UtcNow,
                CollectedByStaffId = staffUserId,
                Status = SpecimenStatus.Collected,
                RejectionReason = SpecimenRejectionReason.None,
                RejectionNotes = request.Notes?.Trim()
            };

            await _context.LabSpecimens.AddAsync(specimen, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapSpecimenToResponse(specimen, patient.User?.FullName, patient.MedicalRecordNumber, staffUser?.FullName, null));
        }

        public async Task<Result<LabSpecimenResponse>> ReceiveSpecimenInLabAsync(Guid specimenId, string staffUserId, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.LabSpecimens
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.CollectedByStaff)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<LabSpecimenResponse>(LaboratoryErrors.SpecimenNotFound);
            }

            if (specimen.Status == SpecimenStatus.ReceivedInLab || specimen.Status == SpecimenStatus.Processing || specimen.Status == SpecimenStatus.Completed)
            {
                return Result.Failure<LabSpecimenResponse>(LaboratoryErrors.SpecimenAlreadyReceived);
            }

            if (specimen.Status == SpecimenStatus.Rejected)
            {
                return Result.Failure<LabSpecimenResponse>(LaboratoryErrors.SpecimenAlreadyRejected);
            }

            var staffUser = await _context.Users.FindAsync([staffUserId], cancellationToken);

            specimen.Status = SpecimenStatus.ReceivedInLab;
            specimen.ReceivedAt = DateTime.UtcNow;
            specimen.ReceivedByStaffId = staffUserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapSpecimenToResponse(
                specimen,
                specimen.Patient?.User?.FullName,
                specimen.Patient?.MedicalRecordNumber ?? string.Empty,
                specimen.CollectedByStaff?.FullName,
                staffUser?.FullName
            ));
        }

        public async Task<Result<LabSpecimenResponse>> RejectSpecimenAsync(Guid specimenId, string staffUserId, RejectSpecimenRequest request, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.LabSpecimens
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.CollectedByStaff)
                .Include(s => s.ReceivedByStaff)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<LabSpecimenResponse>(LaboratoryErrors.SpecimenNotFound);
            }

            specimen.Status = SpecimenStatus.Rejected;
            specimen.RejectionReason = request.RejectionReason;
            specimen.RejectionNotes = request.RejectionNotes.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapSpecimenToResponse(
                specimen,
                specimen.Patient?.User?.FullName,
                specimen.Patient?.MedicalRecordNumber ?? string.Empty,
                specimen.CollectedByStaff?.FullName,
                specimen.ReceivedByStaff?.FullName
            ));
        }

        public async Task<Result<IReadOnlyList<LabSpecimenResponse>>> GetWorklistAsync(LabWorklistFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var query = _context.LabSpecimens
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.CollectedByStaff)
                .Include(s => s.ReceivedByStaff)
                .AsQueryable();

            if (filter.Status.HasValue)
            {
                query = query.Where(s => s.Status == filter.Status.Value);
            }

            if (filter.SpecimenType.HasValue)
            {
                query = query.Where(s => s.SpecimenType == filter.SpecimenType.Value);
            }

            if (filter.Date.HasValue)
            {
                var targetDate = filter.Date.Value.Date;
                var nextDate = targetDate.AddDays(1);
                query = query.Where(s => s.CollectedAt >= targetDate && s.CollectedAt < nextDate);
            }

            var specimens = await query
                .OrderByDescending(s => s.CollectedAt)
                .ToListAsync(cancellationToken);

            var list = specimens.Select(s => MapSpecimenToResponse(
                s,
                s.Patient?.User?.FullName,
                s.Patient?.MedicalRecordNumber ?? string.Empty,
                s.CollectedByStaff?.FullName,
                s.ReceivedByStaff?.FullName
            )).ToList();

            return Result.Success<IReadOnlyList<LabSpecimenResponse>>(list);
        }

        public async Task<Result<LabSpecimenResponse>> GetSpecimenByIdAsync(Guid specimenId, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.LabSpecimens
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.CollectedByStaff)
                .Include(s => s.ReceivedByStaff)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<LabSpecimenResponse>(LaboratoryErrors.SpecimenNotFound);
            }

            return Result.Success(MapSpecimenToResponse(
                specimen,
                specimen.Patient?.User?.FullName,
                specimen.Patient?.MedicalRecordNumber ?? string.Empty,
                specimen.CollectedByStaff?.FullName,
                specimen.ReceivedByStaff?.FullName
            ));
        }

        #endregion

        #region Multi-Parameter Result Entry, Flagging, & Delta Checks

        public async Task<Result<IReadOnlyList<LabTestParameterResultResponse>>> EnterResultsAsync(Guid specimenId, string techUserId, BatchEnterLabResultsRequest request, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.LabSpecimens
                .Include(s => s.Patient)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<IReadOnlyList<LabTestParameterResultResponse>>(LaboratoryErrors.SpecimenNotFound);
            }

            var tech = await _context.Users.FindAsync([techUserId], cancellationToken);
            var resultsToReturn = new List<LabTestParameterResultResponse>();

            foreach (var paramReq in request.Parameters)
            {
                var flag = CalculateResultFlag(paramReq.NumericValue, paramReq.ReferenceRangeLow, paramReq.ReferenceRangeHigh, paramReq.CriticalLow, paramReq.CriticalHigh);

                // Delta Check against patient previous result for this parameter
                decimal? prevValue = null;
                DateTime? prevDate = null;
                double? deltaPercent = null;
                bool isDeltaFlagged = false;

                if (paramReq.NumericValue.HasValue)
                {
                    var prevResult = await _context.LabTestParameterResults
                        .Where(r => r.LabSpecimen!.PatientId == specimen.PatientId
                            && r.ParameterCode == paramReq.ParameterCode
                            && r.LabSpecimenId != specimenId
                            && r.NumericValue.HasValue)
                        .OrderByDescending(r => r.PerformedAt)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (prevResult != null && prevResult.NumericValue.HasValue && prevResult.NumericValue.Value > 0)
                    {
                        prevValue = prevResult.NumericValue.Value;
                        prevDate = prevResult.PerformedAt;
                        deltaPercent = (double)Math.Round(Math.Abs(paramReq.NumericValue.Value - prevResult.NumericValue.Value) / prevResult.NumericValue.Value * 100m, 2);

                        // Delta alert if > 50% change from baseline
                        if (deltaPercent >= 50.0)
                        {
                            isDeltaFlagged = true;
                        }
                    }
                }

                var paramResult = new LabTestParameterResult
                {
                    Id = Guid.NewGuid(),
                    LabSpecimenId = specimenId,
                    DiagnosticOrderItemId = paramReq.DiagnosticOrderItemId,
                    ParameterCode = paramReq.ParameterCode.Trim().ToUpperInvariant(),
                    ParameterName = paramReq.ParameterName.Trim(),
                    NumericValue = paramReq.NumericValue,
                    TextValue = paramReq.TextValue?.Trim(),
                    Unit = paramReq.Unit.Trim(),
                    ReferenceRangeLow = paramReq.ReferenceRangeLow,
                    ReferenceRangeHigh = paramReq.ReferenceRangeHigh,
                    CriticalLow = paramReq.CriticalLow,
                    CriticalHigh = paramReq.CriticalHigh,
                    Flag = flag,
                    PreviousValue = prevValue,
                    PreviousResultDate = prevDate,
                    DeltaChangePercent = deltaPercent,
                    IsDeltaFlagged = isDeltaFlagged,
                    PerformedByTechId = techUserId,
                    PerformedAt = DateTime.UtcNow
                };

                await _context.LabTestParameterResults.AddAsync(paramResult, cancellationToken);

                resultsToReturn.Add(new LabTestParameterResultResponse(
                    Id: paramResult.Id,
                    LabSpecimenId: paramResult.LabSpecimenId,
                    DiagnosticOrderItemId: paramResult.DiagnosticOrderItemId,
                    ParameterCode: paramResult.ParameterCode,
                    ParameterName: paramResult.ParameterName,
                    NumericValue: paramResult.NumericValue,
                    TextValue: paramResult.TextValue,
                    Unit: paramResult.Unit,
                    ReferenceRangeLow: paramResult.ReferenceRangeLow,
                    ReferenceRangeHigh: paramResult.ReferenceRangeHigh,
                    CriticalLow: paramResult.CriticalLow,
                    CriticalHigh: paramResult.CriticalHigh,
                    Flag: paramResult.Flag,
                    PreviousValue: paramResult.PreviousValue,
                    PreviousResultDate: paramResult.PreviousResultDate,
                    DeltaChangePercent: paramResult.DeltaChangePercent,
                    IsDeltaFlagged: paramResult.IsDeltaFlagged,
                    PerformedByTechName: tech?.FullName,
                    PerformedAt: paramResult.PerformedAt
                ));
            }

            specimen.Status = SpecimenStatus.Processing;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success<IReadOnlyList<LabTestParameterResultResponse>>(resultsToReturn);
        }

        public async Task<Result<IReadOnlyList<LabTestParameterResultResponse>>> GetSpecimenResultsAsync(Guid specimenId, CancellationToken cancellationToken = default)
        {
            var results = await _context.LabTestParameterResults
                .Where(r => r.LabSpecimenId == specimenId)
                .Include(r => r.PerformedByTech)
                .OrderBy(r => r.ParameterName)
                .ToListAsync(cancellationToken);

            var list = results.Select(r => new LabTestParameterResultResponse(
                Id: r.Id,
                LabSpecimenId: r.LabSpecimenId,
                DiagnosticOrderItemId: r.DiagnosticOrderItemId,
                ParameterCode: r.ParameterCode,
                ParameterName: r.ParameterName,
                NumericValue: r.NumericValue,
                TextValue: r.TextValue,
                Unit: r.Unit,
                ReferenceRangeLow: r.ReferenceRangeLow,
                ReferenceRangeHigh: r.ReferenceRangeHigh,
                CriticalLow: r.CriticalLow,
                CriticalHigh: r.CriticalHigh,
                Flag: r.Flag,
                PreviousValue: r.PreviousValue,
                PreviousResultDate: r.PreviousResultDate,
                DeltaChangePercent: r.DeltaChangePercent,
                IsDeltaFlagged: r.IsDeltaFlagged,
                PerformedByTechName: r.PerformedByTech?.FullName,
                PerformedAt: r.PerformedAt
            )).ToList();

            return Result.Success<IReadOnlyList<LabTestParameterResultResponse>>(list);
        }

        #endregion

        #region Pathologist Verification & Panic Value Alerting

        public async Task<Result<LabVerificationResponse>> VerifyReportAsync(Guid specimenId, string pathologistUserId, VerifyLabReportRequest request, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.LabSpecimens
                .Include(s => s.Results)
                .Include(s => s.VerificationReport)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<LabVerificationResponse>(LaboratoryErrors.SpecimenNotFound);
            }

            if (!specimen.Results.Any())
            {
                return Result.Failure<LabVerificationResponse>(LaboratoryErrors.NoResultsToVerify);
            }

            var pathologist = await _context.Users.FindAsync([pathologistUserId], cancellationToken);

            var hasPanic = specimen.Results.Any(r => r.Flag == ResultFlag.CriticalPanicHigh || r.Flag == ResultFlag.CriticalPanicLow);

            var report = specimen.VerificationReport ?? new LabVerificationReport { Id = Guid.NewGuid(), LabSpecimenId = specimenId };

            report.VerifiedByDoctorId = pathologistUserId;
            report.VerifiedAt = DateTime.UtcNow;
            report.PathologistComments = request.PathologistComments?.Trim();
            report.IsVerified = true;
            report.HasPanicValues = hasPanic;
            report.IsPanicAlertNotified = hasPanic;

            specimen.Status = SpecimenStatus.Completed;

            if (specimen.VerificationReport == null)
            {
                await _context.LabVerificationReports.AddAsync(report, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new LabVerificationResponse(
                Id: report.Id,
                LabSpecimenId: report.LabSpecimenId,
                VerifiedByDoctorName: pathologist?.FullName,
                VerifiedAt: report.VerifiedAt,
                PathologistComments: report.PathologistComments,
                IsVerified: report.IsVerified,
                HasPanicValues: report.HasPanicValues,
                IsPanicAlertNotified: report.IsPanicAlertNotified,
                PanicAcknowledgedByDoctorName: null,
                PanicAcknowledgedAt: null,
                PanicAcknowledgeNotes: null
            ));
        }

        public async Task<Result<LabVerificationResponse>> AcknowledgePanicAlertAsync(Guid specimenId, string doctorUserId, AcknowledgePanicAlertRequest request, CancellationToken cancellationToken = default)
        {
            var report = await _context.LabVerificationReports
                .Include(r => r.VerifiedByDoctor)
                .FirstOrDefaultAsync(r => r.LabSpecimenId == specimenId, cancellationToken);

            if (report == null || !report.HasPanicValues)
            {
                return Result.Failure<LabVerificationResponse>(LaboratoryErrors.NoPanicAlertToAcknowledge);
            }

            var doctor = await _context.Users.FindAsync([doctorUserId], cancellationToken);

            report.PanicAcknowledgedByDoctorId = doctorUserId;
            report.PanicAcknowledgedAt = DateTime.UtcNow;
            report.PanicAcknowledgeNotes = request.AcknowledgeNotes.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new LabVerificationResponse(
                Id: report.Id,
                LabSpecimenId: report.LabSpecimenId,
                VerifiedByDoctorName: report.VerifiedByDoctor?.FullName,
                VerifiedAt: report.VerifiedAt,
                PathologistComments: report.PathologistComments,
                IsVerified: report.IsVerified,
                HasPanicValues: report.HasPanicValues,
                IsPanicAlertNotified: report.IsPanicAlertNotified,
                PanicAcknowledgedByDoctorName: doctor?.FullName,
                PanicAcknowledgedAt: report.PanicAcknowledgedAt,
                PanicAcknowledgeNotes: report.PanicAcknowledgeNotes
            ));
        }

        public async Task<Result<LabVerificationResponse>> GetVerificationReportAsync(Guid specimenId, CancellationToken cancellationToken = default)
        {
            var report = await _context.LabVerificationReports
                .Include(r => r.VerifiedByDoctor)
                .Include(r => r.PanicAcknowledgedByDoctor)
                .FirstOrDefaultAsync(r => r.LabSpecimenId == specimenId, cancellationToken);

            if (report == null)
            {
                return Result.Failure<LabVerificationResponse>(LaboratoryErrors.SpecimenNotFound);
            }

            return Result.Success(new LabVerificationResponse(
                Id: report.Id,
                LabSpecimenId: report.LabSpecimenId,
                VerifiedByDoctorName: report.VerifiedByDoctor?.FullName,
                VerifiedAt: report.VerifiedAt,
                PathologistComments: report.PathologistComments,
                IsVerified: report.IsVerified,
                HasPanicValues: report.HasPanicValues,
                IsPanicAlertNotified: report.IsPanicAlertNotified,
                PanicAcknowledgedByDoctorName: report.PanicAcknowledgedByDoctor?.FullName,
                PanicAcknowledgedAt: report.PanicAcknowledgedAt,
                PanicAcknowledgeNotes: report.PanicAcknowledgeNotes
            ));
        }

        #endregion

        #region Standardized Printable Lab Report

        public async Task<Result<LabReportPrintResponse>> GeneratePrintableReportAsync(Guid specimenId, CancellationToken cancellationToken = default)
        {
            var specimen = await _context.LabSpecimens
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.Results).ThenInclude(r => r.PerformedByTech)
                .Include(s => s.VerificationReport).ThenInclude(v => v!.VerifiedByDoctor)
                .FirstOrDefaultAsync(s => s.Id == specimenId, cancellationToken);

            if (specimen == null)
            {
                return Result.Failure<LabReportPrintResponse>(LaboratoryErrors.SpecimenNotFound);
            }

            var patient = specimen.Patient;
            var patientUser = patient?.User;

            int age = patient?.DateOfBirth != default
                ? DateTime.UtcNow.Year - patient.DateOfBirth.Year
                : 0;

            var resultsList = specimen.Results.Select(r => new LabTestParameterResultResponse(
                Id: r.Id,
                LabSpecimenId: r.LabSpecimenId,
                DiagnosticOrderItemId: r.DiagnosticOrderItemId,
                ParameterCode: r.ParameterCode,
                ParameterName: r.ParameterName,
                NumericValue: r.NumericValue,
                TextValue: r.TextValue,
                Unit: r.Unit,
                ReferenceRangeLow: r.ReferenceRangeLow,
                ReferenceRangeHigh: r.ReferenceRangeHigh,
                CriticalLow: r.CriticalLow,
                CriticalHigh: r.CriticalHigh,
                Flag: r.Flag,
                PreviousValue: r.PreviousValue,
                PreviousResultDate: r.PreviousResultDate,
                DeltaChangePercent: r.DeltaChangePercent,
                IsDeltaFlagged: r.IsDeltaFlagged,
                PerformedByTechName: r.PerformedByTech?.FullName,
                PerformedAt: r.PerformedAt
            )).ToList();

            var htmlRows = string.Join("\n", resultsList.Select(r =>
            {
                var valStr = r.NumericValue?.ToString("0.##") ?? r.TextValue ?? "-";
                var refRangeStr = (r.ReferenceRangeLow.HasValue && r.ReferenceRangeHigh.HasValue)
                    ? $"{r.ReferenceRangeLow.Value:0.##} - {r.ReferenceRangeHigh.Value:0.##}"
                    : "-";
                var flagBadge = r.Flag switch
                {
                    ResultFlag.CriticalPanicHigh => "<span style='color:red; font-weight:bold;'>CRITICAL HIGH (PANIC)</span>",
                    ResultFlag.CriticalPanicLow => "<span style='color:red; font-weight:bold;'>CRITICAL LOW (PANIC)</span>",
                    ResultFlag.AbnormalHigh => "<span style='color:orange; font-weight:bold;'>HIGH</span>",
                    ResultFlag.AbnormalLow => "<span style='color:orange; font-weight:bold;'>LOW</span>",
                    _ => "<span style='color:green;'>NORMAL</span>"
                };
                var deltaBadge = r.IsDeltaFlagged ? $"<br/><small style='color:purple;'>Delta: +{r.DeltaChangePercent}% from {r.PreviousValue:0.##}</small>" : "";

                return $"<tr><td><strong>{r.ParameterName}</strong> ({r.ParameterCode})</td><td>{valStr} {r.Unit}</td><td>{flagBadge}{deltaBadge}</td><td>{refRangeStr} {r.Unit}</td></tr>";
            }));

            var html = $@"
<!DOCTYPE html>
<html>
<head>
<title>Laboratory Report - {specimen.AccessionNumber}</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 30px; color: #333; }}
.header {{ text-align: center; border-bottom: 2px solid #0056b3; padding-bottom: 10px; }}
.info-grid {{ display: grid; grid-template-columns: 1fr 1fr; margin: 20px 0; }}
table {{ width: 100%; border-collapse: collapse; margin-top: 20px; }}
th, td {{ border: 1px solid #ddd; padding: 10px; text-align: left; }}
th {{ background-color: #f2f7fb; color: #0056b3; }}
.footer {{ margin-top: 40px; border-top: 1px solid #ddd; padding-top: 15px; }}
</style>
</head>
<body>
<div class='header'>
  <h2>CurexMind Medical Center & Laboratory</h2>
  <h3>Diagnostic Pathology & Clinical Laboratory Report</h3>
  <p><strong>Accession No:</strong> {specimen.AccessionNumber} | <strong>Specimen:</strong> {specimen.SpecimenType} ({specimen.CollectionTube})</p>
</div>
<div class='info-grid'>
  <div>
    <p><strong>Patient Name:</strong> {patientUser?.FullName ?? "Unknown"}</p>
    <p><strong>MRN:</strong> {patient?.MedicalRecordNumber ?? "-"}</p>
    <p><strong>Age / Gender:</strong> {age} Yrs / {patient?.Gender.ToString() ?? "-"}</p>
  </div>
  <div>
    <p><strong>Collected:</strong> {specimen.CollectedAt:yyyy-MM-dd HH:mm} UTC</p>
    <p><strong>Received in Lab:</strong> {specimen.ReceivedAt:yyyy-MM-dd HH:mm} UTC</p>
    <p><strong>Verified by:</strong> {specimen.VerificationReport?.VerifiedByDoctor?.FullName ?? "Pending Sign-off"}</p>
  </div>
</div>
<table>
  <thead>
    <tr>
      <th>Test Parameter</th>
      <th>Result</th>
      <th>Flag & Delta Check</th>
      <th>Reference Interval</th>
    </tr>
  </thead>
  <tbody>
    {htmlRows}
  </tbody>
</table>
<div class='footer'>
  <p><strong>Pathologist Comments:</strong> {specimen.VerificationReport?.PathologistComments ?? "None"}</p>
  <p><em>Electronic signature verified and released by laboratory information system.</em></p>
</div>
</body>
</html>";

            return Result.Success(new LabReportPrintResponse(
                SpecimenId: specimen.Id,
                AccessionNumber: specimen.AccessionNumber,
                PatientName: patientUser?.FullName ?? "Unknown",
                MedicalRecordNumber: patient?.MedicalRecordNumber ?? string.Empty,
                Gender: patient?.Gender.ToString() ?? "Unknown",
                Age: age,
                SpecimenType: specimen.SpecimenType,
                CollectedAt: specimen.CollectedAt,
                ReceivedAt: specimen.ReceivedAt,
                VerifiedAt: specimen.VerificationReport?.VerifiedAt,
                VerifiedByDoctorName: specimen.VerificationReport?.VerifiedByDoctor?.FullName,
                HasPanicValues: specimen.VerificationReport?.HasPanicValues ?? false,
                Results: resultsList,
                PathologistComments: specimen.VerificationReport?.PathologistComments,
                PrintableHtmlReport: html
            ));
        }

        #endregion

        #region Private Helpers

        private static ResultFlag CalculateResultFlag(decimal? val, decimal? low, decimal? high, decimal? critLow, decimal? critHigh)
        {
            if (!val.HasValue) return ResultFlag.Normal;

            if (critHigh.HasValue && val.Value >= critHigh.Value)
            {
                return ResultFlag.CriticalPanicHigh;
            }

            if (critLow.HasValue && val.Value <= critLow.Value)
            {
                return ResultFlag.CriticalPanicLow;
            }

            if (high.HasValue && val.Value > high.Value)
            {
                return ResultFlag.AbnormalHigh;
            }

            if (low.HasValue && val.Value < low.Value)
            {
                return ResultFlag.AbnormalLow;
            }

            return ResultFlag.Normal;
        }

        private static LabSpecimenResponse MapSpecimenToResponse(LabSpecimen s, string? patientName, string mrn, string? collectedByName, string? receivedByName)
        {
            var slip = $"[BARCODE: {s.AccessionNumber}] | PATIENT: {patientName} | MRN: {mrn} | TYPE: {s.SpecimenType} | TUBE: {s.CollectionTube} | TIME: {s.CollectedAt:yyyy-MM-dd HH:mm}";

            return new LabSpecimenResponse(
                Id: s.Id,
                AccessionNumber: s.AccessionNumber,
                BarcodeString: s.BarcodeString,
                PatientId: s.PatientId,
                PatientName: patientName ?? "Unknown Patient",
                MedicalRecordNumber: mrn,
                DiagnosticOrderId: s.DiagnosticOrderId,
                SpecimenType: s.SpecimenType,
                CollectionTube: s.CollectionTube,
                CollectedAt: s.CollectedAt,
                CollectedByName: collectedByName,
                ReceivedAt: s.ReceivedAt,
                ReceivedByName: receivedByName,
                Status: s.Status,
                RejectionReason: s.RejectionReason,
                RejectionNotes: s.RejectionNotes,
                PrintableBarcodeSlip: slip
            );
        }

        #endregion
    }
}
