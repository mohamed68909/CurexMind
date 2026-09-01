using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.EMPI;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class EmpiAndPortalService : IEmpiAndPortalService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmpiAndPortalService> _logger;

        public EmpiAndPortalService(
            ApplicationDbContext context,
            ILogger<EmpiAndPortalService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region EMPI Probabilistic Deduplication & Merging

        public async Task<Result<IReadOnlyList<PotentialDuplicateResponse>>> ScanAndGetPotentialDuplicatesAsync(CancellationToken cancellationToken = default)
        {
            var patients = await _context.Patients
                .Include(p => p.User)
                .Where(p => !p.IsDeleted)
                .ToListAsync(cancellationToken);

            for (int i = 0; i < patients.Count; i++)
            {
                for (int j = i + 1; j < patients.Count; j++)
                {
                    var p1 = patients[i];
                    var p2 = patients[j];

                    decimal score = 0;
                    var reasons = new List<string>();

                    var nationalId1 = p1.NationalId?.Trim();
                    var nationalId2 = p2.NationalId?.Trim();
                    if (!string.IsNullOrEmpty(nationalId1) && !string.IsNullOrEmpty(nationalId2) &&
                        string.Equals(nationalId1, nationalId2, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 60m;
                        reasons.Add("Exact National ID Match");
                    }

                    var phone1 = p1.User?.PhoneNumber?.Trim();
                    var phone2 = p2.User?.PhoneNumber?.Trim();
                    if (!string.IsNullOrEmpty(phone1) && !string.IsNullOrEmpty(phone2) &&
                        string.Equals(phone1, phone2, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 30m;
                        reasons.Add("Exact Phone Number Match");
                    }

                    var name1 = (p1.User?.FullName ?? string.Empty).Trim().ToLowerInvariant();
                    var name2 = (p2.User?.FullName ?? string.Empty).Trim().ToLowerInvariant();
                    if (!string.IsNullOrEmpty(name1) && !string.IsNullOrEmpty(name2))
                    {
                        if (name1 == name2)
                        {
                            score += 40m;
                            reasons.Add("Exact Full Name Match");
                        }
                        else if (name1.Contains(name2) || name2.Contains(name1))
                        {
                            score += 20m;
                            reasons.Add("Partial Name Match");
                        }
                    }

                    if (p1.DateOfBirth.Date == p2.DateOfBirth.Date && p1.DateOfBirth != default)
                    {
                        score += 30m;
                        reasons.Add("Exact Date of Birth Match");
                    }

                    if (score >= 70m)
                    {
                        var existing = await _context.PatientDuplicateMatches
                            .FirstOrDefaultAsync(m => (m.PrimaryPatientId == p1.PatientId && m.CandidatePatientId == p2.PatientId) ||
                                                      (m.PrimaryPatientId == p2.PatientId && m.CandidatePatientId == p1.PatientId), cancellationToken);

                        if (existing == null)
                        {
                            var match = new PatientDuplicateMatch
                            {
                                Id = Guid.CreateVersion7(),
                                PrimaryPatientId = p1.PatientId,
                                CandidatePatientId = p2.PatientId,
                                MatchScore = Math.Min(100m, score),
                                MatchReasons = string.Join("; ", reasons),
                                Status = score >= 90m ? DuplicateMatchConfidence.ExactMatch : DuplicateMatchConfidence.HighProbability
                            };
                            await _context.PatientDuplicateMatches.AddAsync(match, cancellationToken);
                        }
                    }
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            var matches = await _context.PatientDuplicateMatches
                .Include(m => m.PrimaryPatient).ThenInclude(p => p.User)
                .Include(m => m.CandidatePatient).ThenInclude(p => p.User)
                .Where(m => m.Status != DuplicateMatchConfidence.Dismissed)
                .OrderByDescending(m => m.MatchScore)
                .ToListAsync(cancellationToken);

            var responses = matches.Select(m => new PotentialDuplicateResponse(
                Id: m.Id,
                PrimaryPatientId: m.PrimaryPatientId,
                PrimaryPatientName: m.PrimaryPatient?.User?.FullName ?? "Unknown",
                PrimaryPatientMrn: m.PrimaryPatient?.MedicalRecordNumber ?? "-",
                PrimaryPatientNationalId: m.PrimaryPatient?.NationalId,
                PrimaryPatientPhone: m.PrimaryPatient?.User?.PhoneNumber,
                CandidatePatientId: m.CandidatePatientId,
                CandidatePatientName: m.CandidatePatient?.User?.FullName ?? "Unknown",
                CandidatePatientMrn: m.CandidatePatient?.MedicalRecordNumber ?? "-",
                CandidatePatientNationalId: m.CandidatePatient?.NationalId,
                CandidatePatientPhone: m.CandidatePatient?.User?.PhoneNumber,
                MatchScore: m.MatchScore,
                MatchReasons: m.MatchReasons,
                Status: m.Status
            )).ToList();

            return Result.Success<IReadOnlyList<PotentialDuplicateResponse>>(responses);
        }

        public async Task<Result<MergePatientResponse>> MergePatientRecordsAsync(MergePatientRequest request, string staffUserId, CancellationToken cancellationToken = default)
        {
            if (request.SourcePatientId == request.TargetPatientId)
            {
                return Result.Failure<MergePatientResponse>(EmpiErrors.InvalidMergeTarget);
            }

            var source = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.SourcePatientId, cancellationToken);

            if (source == null)
            {
                return Result.Failure<MergePatientResponse>(PatientErrors.NotFound);
            }

            var target = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.TargetPatientId, cancellationToken);

            if (target == null)
            {
                return Result.Failure<MergePatientResponse>(PatientErrors.NotFound);
            }

            // 1. Reassign Appointments
            var appts = await _context.Appointments.Where(a => a.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var a in appts) a.PatientId = target.PatientId;

            // 2. Reassign Prescriptions
            var prescriptions = await _context.Prescriptions.Where(p => p.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var p in prescriptions) p.PatientId = target.PatientId;

            // 3. Reassign Diagnostic Orders
            var orders = await _context.DiagnosticOrders.Where(d => d.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var d in orders) d.PatientId = target.PatientId;

            // 4. Reassign Clinical Encounters
            var encounters = await _context.ClinicalEncounters.Where(e => e.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var e in encounters) e.PatientId = target.PatientId;

            // 5. Reassign Clinical Problems
            var problems = await _context.ClinicalProblems.Where(c => c.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var c in problems) c.PatientId = target.PatientId;

            // 6. Reassign Inpatient Stays
            var stays = await _context.Stays.Where(s => s.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var s in stays) s.PatientId = target.PatientId;

            // 7. Reassign Surgery Bookings
            var surgeries = await _context.SurgeryBookings.Where(s => s.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var s in surgeries) s.PatientId = target.PatientId;

            // 8. Reassign Billing Charges & Invoices
            var charges = await _context.BillingChargeItems.Where(b => b.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var b in charges) b.PatientId = target.PatientId;

            var invoices = await _context.Invoices.Where(i => i.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var i in invoices) i.PatientId = target.PatientId;

            // 9. Reassign Telemedicine Sessions
            var teleSessions = await _context.TelemedicineSessions.Where(t => t.PatientId == source.PatientId).ToListAsync(cancellationToken);
            foreach (var t in teleSessions) t.PatientId = target.PatientId;

            // Retire source patient
            source.IsDeleted = true;
            source.Notes = $"Merged into target MRN {target.MedicalRecordNumber}. Reason: {request.ClinicalReason.Trim()}";

            var summary = $"Merged {appts.Count} appointments, {prescriptions.Count} prescriptions, {orders.Count} orders, {encounters.Count} encounters, {problems.Count} problems, {stays.Count} stays, {surgeries.Count} surgeries, {charges.Count} billing charges, {invoices.Count} invoices, {teleSessions.Count} telemedicine sessions. Reason: {request.ClinicalReason.Trim()}";

            var audit = new PatientMergeAudit
            {
                Id = Guid.CreateVersion7(),
                SourcePatientId = source.PatientId,
                TargetPatientId = target.PatientId,
                MergedByStaffUserId = staffUserId,
                MergedAt = DateTime.UtcNow,
                MergedEntitiesSummary = summary,
                IsUnmerged = false
            };

            await _context.PatientMergeAudits.AddAsync(audit, cancellationToken);

            // Update duplicate match statuses
            var duplicateMatches = await _context.PatientDuplicateMatches
                .Where(m => (m.PrimaryPatientId == source.PatientId && m.CandidatePatientId == target.PatientId) ||
                            (m.PrimaryPatientId == target.PatientId && m.CandidatePatientId == source.PatientId))
                .ToListAsync(cancellationToken);

            foreach (var m in duplicateMatches)
            {
                m.Status = DuplicateMatchConfidence.ExactMatch;
                m.ResolvedByStaffUserId = staffUserId;
                m.ResolvedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new MergePatientResponse(
                MergeAuditId: audit.Id,
                SourcePatientId: source.PatientId,
                TargetPatientId: target.PatientId,
                TargetPatientName: target.User?.FullName ?? "Unknown",
                TargetPatientMrn: target.MedicalRecordNumber,
                MergedAt: audit.MergedAt,
                MergedEntitiesSummary: audit.MergedEntitiesSummary
            ));
        }

        public async Task<Result<bool>> UnmergePatientRecordsAsync(Guid mergeAuditId, string staffUserId, CancellationToken cancellationToken = default)
        {
            var audit = await _context.PatientMergeAudits.FindAsync([mergeAuditId], cancellationToken);
            if (audit == null)
            {
                return Result.Failure<bool>(EmpiErrors.MergeAuditNotFound);
            }

            var source = await _context.Patients.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.PatientId == audit.SourcePatientId, cancellationToken);
            if (source != null)
            {
                source.IsDeleted = false;
            }

            audit.IsUnmerged = true;
            audit.UnmergedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(true);
        }

        #endregion

        #region Patient Proxy Access & Family Delegation

        public async Task<Result<ProxyAccessResponse>> GrantProxyAccessAsync(GrantProxyAccessRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<ProxyAccessResponse>(PatientErrors.NotFound);
            }

            var proxyUser = await _context.Users.FindAsync([request.ProxyUserId], cancellationToken);

            var access = new PatientProxyAccess
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                ProxyUserId = request.ProxyUserId,
                Relationship = request.Relationship,
                HasAccessToRecords = request.HasAccessToRecords,
                HasAccessToAppointments = request.HasAccessToAppointments,
                HasAccessToBilling = request.HasAccessToBilling,
                Status = ProxyAccessStatus.Active,
                GrantedAt = DateTime.UtcNow,
                ExpiresAt = request.ExpiresAt
            };

            await _context.PatientProxyAccesses.AddAsync(access, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ProxyAccessResponse(
                Id: access.Id,
                PatientId: access.PatientId,
                PatientName: patient.User?.FullName,
                ProxyUserId: access.ProxyUserId,
                ProxyUserName: proxyUser?.FullName,
                Relationship: access.Relationship,
                HasAccessToRecords: access.HasAccessToRecords,
                HasAccessToAppointments: access.HasAccessToAppointments,
                HasAccessToBilling: access.HasAccessToBilling,
                Status: access.Status,
                GrantedAt: access.GrantedAt,
                ExpiresAt: access.ExpiresAt
            ));
        }

        public async Task<Result<IReadOnlyList<ProxyAccessResponse>>> GetProxyAccessForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var accesses = await _context.PatientProxyAccesses
                .Include(p => p.Patient).ThenInclude(pt => pt.User)
                .Include(p => p.ProxyUser)
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.GrantedAt)
                .ToListAsync(cancellationToken);

            var responses = accesses.Select(a => new ProxyAccessResponse(
                Id: a.Id,
                PatientId: a.PatientId,
                PatientName: a.Patient?.User?.FullName,
                ProxyUserId: a.ProxyUserId,
                ProxyUserName: a.ProxyUser?.FullName,
                Relationship: a.Relationship,
                HasAccessToRecords: a.HasAccessToRecords,
                HasAccessToAppointments: a.HasAccessToAppointments,
                HasAccessToBilling: a.HasAccessToBilling,
                Status: a.Status,
                GrantedAt: a.GrantedAt,
                ExpiresAt: a.ExpiresAt
            )).ToList();

            return Result.Success<IReadOnlyList<ProxyAccessResponse>>(responses);
        }

        public async Task<Result<bool>> RevokeProxyAccessAsync(Guid proxyAccessId, CancellationToken cancellationToken = default)
        {
            var access = await _context.PatientProxyAccesses.FindAsync([proxyAccessId], cancellationToken);
            if (access == null)
            {
                return Result.Failure<bool>(EmpiErrors.ProxyAccessNotFound);
            }

            access.Status = ProxyAccessStatus.Revoked;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(true);
        }

        #endregion

        #region Patient Portal Secure Messaging

        public async Task<Result<PortalMessageResponse>> SendPortalMessageAsync(SendPortalMessageRequest request, string senderUserId, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<PortalMessageResponse>(PatientErrors.NotFound);
            }

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);

            if (doctor == null)
            {
                return Result.Failure<PortalMessageResponse>(TelemedicineErrors.DoctorNotFound);
            }

            var sender = await _context.Users.FindAsync([senderUserId], cancellationToken);

            var message = new PortalSecureMessage
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                SenderType = request.SenderType,
                SenderUserId = senderUserId,
                Subject = request.Subject.Trim(),
                MessageBody = request.MessageBody.Trim(),
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _context.PortalSecureMessages.AddAsync(message, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PortalMessageResponse(
                Id: message.Id,
                PatientId: message.PatientId,
                PatientName: patient.User?.FullName,
                DoctorId: message.DoctorId,
                DoctorName: doctor.FullName ?? doctor.User?.FullName,
                SenderType: message.SenderType,
                SenderUserId: message.SenderUserId,
                SenderName: sender?.FullName,
                Subject: message.Subject,
                MessageBody: message.MessageBody,
                SentAt: message.SentAt,
                IsRead: message.IsRead,
                ReadAt: message.ReadAt
            ));
        }

        public async Task<Result<IReadOnlyList<PortalMessageResponse>>> GetPortalMessagesAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var messages = await _context.PortalSecureMessages
                .Include(m => m.Patient).ThenInclude(p => p.User)
                .Include(m => m.Doctor).ThenInclude(d => d.User)
                .Include(m => m.SenderUser)
                .Where(m => m.PatientId == patientId)
                .OrderBy(m => m.SentAt)
                .ToListAsync(cancellationToken);

            var responses = messages.Select(m => new PortalMessageResponse(
                Id: m.Id,
                PatientId: m.PatientId,
                PatientName: m.Patient?.User?.FullName,
                DoctorId: messageDoctorId(m),
                DoctorName: m.Doctor?.FullName ?? m.Doctor?.User?.FullName,
                SenderType: m.SenderType,
                SenderUserId: m.SenderUserId,
                SenderName: m.SenderUser?.FullName,
                Subject: m.Subject,
                MessageBody: m.MessageBody,
                SentAt: m.SentAt,
                IsRead: m.IsRead,
                ReadAt: m.ReadAt
            )).ToList();

            return Result.Success<IReadOnlyList<PortalMessageResponse>>(responses);
        }

        public async Task<Result<PortalMessageResponse>> MarkMessageAsReadAsync(Guid messageId, CancellationToken cancellationToken = default)
        {
            var message = await _context.PortalSecureMessages
                .Include(m => m.Patient).ThenInclude(p => p.User)
                .Include(m => m.Doctor).ThenInclude(d => d.User)
                .Include(m => m.SenderUser)
                .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

            if (message == null)
            {
                return Result.Failure<PortalMessageResponse>(EmpiErrors.MessageNotFound);
            }

            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PortalMessageResponse(
                Id: message.Id,
                PatientId: message.PatientId,
                PatientName: message.Patient?.User?.FullName,
                DoctorId: message.DoctorId,
                DoctorName: message.Doctor?.FullName ?? message.Doctor?.User?.FullName,
                SenderType: message.SenderType,
                SenderUserId: message.SenderUserId,
                SenderName: message.SenderUser?.FullName,
                Subject: message.Subject,
                MessageBody: message.MessageBody,
                SentAt: message.SentAt,
                IsRead: message.IsRead,
                ReadAt: message.ReadAt
            ));
        }

        private static Guid messageDoctorId(PortalSecureMessage m) => m.DoctorId;

        #endregion
    }
}
