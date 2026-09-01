using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class PatientMedicalProfileService : IPatientMedicalProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PatientMedicalProfileService> _logger;
        private readonly IWebHostEnvironment _environment;

        public PatientMedicalProfileService(
            ApplicationDbContext context,
            ILogger<PatientMedicalProfileService> logger,
            IWebHostEnvironment environment)
        {
            _context = context;
            _logger = logger;
            _environment = environment;
        }

        #region Medical Profile Overview

        public async Task<Result<PatientMedicalProfileResponse>> GetMedicalProfileAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User).ThenInclude(u => u!.ProfileImage)
                .Include(p => p.EmergencyContacts)
                .Include(p => p.Allergies)
                .Include(p => p.Conditions)
                .Include(p => p.VitalSignsRecords.OrderByDescending(v => v.RecordedAt).Take(1))
                    .ThenInclude(v => v.RecordedByStaff)
                .Include(p => p.Documents.OrderByDescending(d => d.CreatedOn).Take(10))
                    .ThenInclude(d => d.UploadedByUser)
                .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<PatientMedicalProfileResponse>(PatientMedicalErrors.PatientNotFound);
            }

            var demographics = new PatientResponseDto(
                patient.PatientId,
                patient.MedicalRecordNumber,
                patient.User?.FullName ?? "Unknown",
                patient.Gender,
                patient.DateOfBirth,
                CalculateAge(patient.DateOfBirth),
                patient.SocialStatus,
                patient.BloodType,
                patient.User?.PhoneNumber ?? string.Empty,
                patient.User?.Email ?? string.Empty,
                patient.NationalId,
                patient.PassportNumber,
                patient.Occupation,
                patient.Address,
                patient.City,
                patient.Governorate,
                patient.Notes,
                patient.User?.ProfileImage?.StoredFileName,
                patient.CreatedOn
            );

            var contacts = patient.EmergencyContacts
                .OrderByDescending(e => e.IsPrimary)
                .ThenBy(e => e.FullName)
                .Select(e => new EmergencyContactResponse(
                    e.Id,
                    e.PatientId,
                    e.FullName,
                    e.Relationship,
                    e.PhoneNumber,
                    e.AlternativePhoneNumber,
                    e.IsPrimary,
                    e.Notes
                ))
                .ToList();

            var allergies = patient.Allergies
                .OrderByDescending(a => a.Severity)
                .Select(a => new PatientAllergyResponse(
                    a.Id,
                    a.PatientId,
                    a.Allergen,
                    a.AllergenType,
                    a.Severity,
                    a.Reaction,
                    a.DiagnosedDate,
                    a.Notes
                ))
                .ToList();

            var conditions = patient.Conditions
                .OrderBy(c => c.Status)
                .ThenBy(c => c.ConditionName)
                .Select(c => new PatientConditionResponse(
                    c.Id,
                    c.PatientId,
                    c.ConditionName,
                    c.ICD10Code,
                    c.Status,
                    c.DiagnosedDate,
                    c.Notes
                ))
                .ToList();

            var latestVitals = patient.VitalSignsRecords.FirstOrDefault();
            VitalSignsResponse? latestVitalsResponse = null;
            if (latestVitals != null)
            {
                latestVitalsResponse = new VitalSignsResponse(
                    latestVitals.Id,
                    latestVitals.PatientId,
                    latestVitals.AppointmentId,
                    latestVitals.RecordedByStaffId,
                    latestVitals.RecordedByStaff?.FullName,
                    latestVitals.RecordedAt,
                    latestVitals.SystolicBP,
                    latestVitals.DiastolicBP,
                    latestVitals.HeartRate,
                    latestVitals.RespiratoryRate,
                    latestVitals.TemperatureCelsius,
                    latestVitals.OxygenSaturation,
                    latestVitals.HeightCm,
                    latestVitals.WeightKg,
                    latestVitals.Bmi,
                    latestVitals.BloodGlucoseMgDl,
                    latestVitals.Notes
                );
            }

            var recentDocs = patient.Documents
                .Select(d => new PatientDocumentResponse(
                    d.Id,
                    d.PatientId,
                    d.Title,
                    d.Category,
                    d.FileName,
                    d.ContentType,
                    d.FileSizeBytes,
                    d.UploadedByUserId,
                    d.UploadedByUser?.FullName,
                    d.CreatedOn,
                    d.Notes
                ))
                .ToList();

            return Result.Success(new PatientMedicalProfileResponse(
                demographics,
                contacts,
                allergies,
                conditions,
                latestVitalsResponse,
                recentDocs
            ));
        }

        #endregion

        #region Emergency Contacts

        public async Task<Result<IReadOnlyList<EmergencyContactResponse>>> GetEmergencyContactsAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<EmergencyContactResponse>>(PatientMedicalErrors.PatientNotFound);
            }

            var contacts = await _context.EmergencyContacts
                .Where(e => e.PatientId == patientId)
                .OrderByDescending(e => e.IsPrimary)
                .ThenBy(e => e.FullName)
                .Select(e => new EmergencyContactResponse(
                    e.Id,
                    e.PatientId,
                    e.FullName,
                    e.Relationship,
                    e.PhoneNumber,
                    e.AlternativePhoneNumber,
                    e.IsPrimary,
                    e.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<EmergencyContactResponse>>(contacts);
        }

        public async Task<Result<EmergencyContactResponse>> AddEmergencyContactAsync(Guid patientId, CreateEmergencyContactRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<EmergencyContactResponse>(PatientMedicalErrors.PatientNotFound);
            }

            if (request.IsPrimary)
            {
                var existingPrimary = await _context.EmergencyContacts
                    .Where(e => e.PatientId == patientId && e.IsPrimary)
                    .ToListAsync(cancellationToken);

                foreach (var ep in existingPrimary)
                {
                    ep.IsPrimary = false;
                }
            }

            var contact = new EmergencyContact
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                FullName = request.FullName.Trim(),
                Relationship = request.Relationship,
                PhoneNumber = request.PhoneNumber.Trim(),
                AlternativePhoneNumber = request.AlternativePhoneNumber?.Trim(),
                IsPrimary = request.IsPrimary,
                Notes = request.Notes?.Trim()
            };

            await _context.EmergencyContacts.AddAsync(contact, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EmergencyContactResponse(
                contact.Id,
                contact.PatientId,
                contact.FullName,
                contact.Relationship,
                contact.PhoneNumber,
                contact.AlternativePhoneNumber,
                contact.IsPrimary,
                contact.Notes
            ));
        }

        public async Task<Result<EmergencyContactResponse>> UpdateEmergencyContactAsync(Guid patientId, Guid contactId, UpdateEmergencyContactRequest request, CancellationToken cancellationToken = default)
        {
            var contact = await _context.EmergencyContacts
                .FirstOrDefaultAsync(e => e.Id == contactId && e.PatientId == patientId, cancellationToken);

            if (contact == null)
            {
                return Result.Failure<EmergencyContactResponse>(PatientMedicalErrors.EmergencyContactNotFound);
            }

            if (request.IsPrimary && !contact.IsPrimary)
            {
                var existingPrimary = await _context.EmergencyContacts
                    .Where(e => e.PatientId == patientId && e.IsPrimary && e.Id != contactId)
                    .ToListAsync(cancellationToken);

                foreach (var ep in existingPrimary)
                {
                    ep.IsPrimary = false;
                }
            }

            contact.FullName = request.FullName.Trim();
            contact.Relationship = request.Relationship;
            contact.PhoneNumber = request.PhoneNumber.Trim();
            contact.AlternativePhoneNumber = request.AlternativePhoneNumber?.Trim();
            contact.IsPrimary = request.IsPrimary;
            contact.Notes = request.Notes?.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EmergencyContactResponse(
                contact.Id,
                contact.PatientId,
                contact.FullName,
                contact.Relationship,
                contact.PhoneNumber,
                contact.AlternativePhoneNumber,
                contact.IsPrimary,
                contact.Notes
            ));
        }

        public async Task<Result> DeleteEmergencyContactAsync(Guid patientId, Guid contactId, CancellationToken cancellationToken = default)
        {
            var contact = await _context.EmergencyContacts
                .FirstOrDefaultAsync(e => e.Id == contactId && e.PatientId == patientId, cancellationToken);

            if (contact == null)
            {
                return Result.Failure(PatientMedicalErrors.EmergencyContactNotFound);
            }

            contact.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        #endregion

        #region Allergies

        public async Task<Result<IReadOnlyList<PatientAllergyResponse>>> GetAllergiesAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<PatientAllergyResponse>>(PatientMedicalErrors.PatientNotFound);
            }

            var allergies = await _context.PatientAllergies
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.Severity)
                .ThenBy(a => a.Allergen)
                .Select(a => new PatientAllergyResponse(
                    a.Id,
                    a.PatientId,
                    a.Allergen,
                    a.AllergenType,
                    a.Severity,
                    a.Reaction,
                    a.DiagnosedDate,
                    a.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<PatientAllergyResponse>>(allergies);
        }

        public async Task<Result<PatientAllergyResponse>> AddAllergyAsync(Guid patientId, CreatePatientAllergyRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<PatientAllergyResponse>(PatientMedicalErrors.PatientNotFound);
            }

            var allergy = new PatientAllergy
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                Allergen = request.Allergen.Trim(),
                AllergenType = request.AllergenType,
                Severity = request.Severity,
                Reaction = request.Reaction.Trim(),
                DiagnosedDate = request.DiagnosedDate,
                Notes = request.Notes?.Trim()
            };

            await _context.PatientAllergies.AddAsync(allergy, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientAllergyResponse(
                allergy.Id,
                allergy.PatientId,
                allergy.Allergen,
                allergy.AllergenType,
                allergy.Severity,
                allergy.Reaction,
                allergy.DiagnosedDate,
                allergy.Notes
            ));
        }

        public async Task<Result> DeleteAllergyAsync(Guid patientId, Guid allergyId, CancellationToken cancellationToken = default)
        {
            var allergy = await _context.PatientAllergies
                .FirstOrDefaultAsync(a => a.Id == allergyId && a.PatientId == patientId, cancellationToken);

            if (allergy == null)
            {
                return Result.Failure(PatientMedicalErrors.AllergyNotFound);
            }

            allergy.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        #endregion

        #region Chronic Conditions

        public async Task<Result<IReadOnlyList<PatientConditionResponse>>> GetConditionsAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<PatientConditionResponse>>(PatientMedicalErrors.PatientNotFound);
            }

            var conditions = await _context.PatientConditions
                .Where(c => c.PatientId == patientId)
                .OrderBy(c => c.Status)
                .ThenBy(c => c.ConditionName)
                .Select(c => new PatientConditionResponse(
                    c.Id,
                    c.PatientId,
                    c.ConditionName,
                    c.ICD10Code,
                    c.Status,
                    c.DiagnosedDate,
                    c.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<PatientConditionResponse>>(conditions);
        }

        public async Task<Result<PatientConditionResponse>> AddConditionAsync(Guid patientId, CreatePatientConditionRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<PatientConditionResponse>(PatientMedicalErrors.PatientNotFound);
            }

            var condition = new PatientCondition
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                ConditionName = request.ConditionName.Trim(),
                ICD10Code = request.ICD10Code?.Trim(),
                Status = request.Status,
                DiagnosedDate = request.DiagnosedDate,
                Notes = request.Notes?.Trim()
            };

            await _context.PatientConditions.AddAsync(condition, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientConditionResponse(
                condition.Id,
                condition.PatientId,
                condition.ConditionName,
                condition.ICD10Code,
                condition.Status,
                condition.DiagnosedDate,
                condition.Notes
            ));
        }

        public async Task<Result<PatientConditionResponse>> UpdateConditionAsync(Guid patientId, Guid conditionId, UpdatePatientConditionRequest request, CancellationToken cancellationToken = default)
        {
            var condition = await _context.PatientConditions
                .FirstOrDefaultAsync(c => c.Id == conditionId && c.PatientId == patientId, cancellationToken);

            if (condition == null)
            {
                return Result.Failure<PatientConditionResponse>(PatientMedicalErrors.ConditionNotFound);
            }

            condition.ConditionName = request.ConditionName.Trim();
            condition.ICD10Code = request.ICD10Code?.Trim();
            condition.Status = request.Status;
            condition.DiagnosedDate = request.DiagnosedDate;
            condition.Notes = request.Notes?.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientConditionResponse(
                condition.Id,
                condition.PatientId,
                condition.ConditionName,
                condition.ICD10Code,
                condition.Status,
                condition.DiagnosedDate,
                condition.Notes
            ));
        }

        public async Task<Result> DeleteConditionAsync(Guid patientId, Guid conditionId, CancellationToken cancellationToken = default)
        {
            var condition = await _context.PatientConditions
                .FirstOrDefaultAsync(c => c.Id == conditionId && c.PatientId == patientId, cancellationToken);

            if (condition == null)
            {
                return Result.Failure(PatientMedicalErrors.ConditionNotFound);
            }

            condition.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        #endregion

        #region Vital Signs

        public async Task<Result<IReadOnlyList<VitalSignsResponse>>> GetVitalSignsHistoryAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<VitalSignsResponse>>(PatientMedicalErrors.PatientNotFound);
            }

            var vitals = await _context.VitalSignsRecords
                .Where(v => v.PatientId == patientId)
                .Include(v => v.RecordedByStaff)
                .OrderByDescending(v => v.RecordedAt)
                .Select(v => new VitalSignsResponse(
                    v.Id,
                    v.PatientId,
                    v.AppointmentId,
                    v.RecordedByStaffId,
                    v.RecordedByStaff != null ? v.RecordedByStaff.FullName : null,
                    v.RecordedAt,
                    v.SystolicBP,
                    v.DiastolicBP,
                    v.HeartRate,
                    v.RespiratoryRate,
                    v.TemperatureCelsius,
                    v.OxygenSaturation,
                    v.HeightCm,
                    v.WeightKg,
                    v.Bmi,
                    v.BloodGlucoseMgDl,
                    v.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<VitalSignsResponse>>(vitals);
        }

        public async Task<Result<VitalSignsResponse>> GetLatestVitalSignsAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var latest = await _context.VitalSignsRecords
                .Where(v => v.PatientId == patientId)
                .Include(v => v.RecordedByStaff)
                .OrderByDescending(v => v.RecordedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latest == null)
            {
                return Result.Failure<VitalSignsResponse>(PatientMedicalErrors.VitalSignsNotFound);
            }

            return Result.Success(new VitalSignsResponse(
                latest.Id,
                latest.PatientId,
                latest.AppointmentId,
                latest.RecordedByStaffId,
                latest.RecordedByStaff?.FullName,
                latest.RecordedAt,
                latest.SystolicBP,
                latest.DiastolicBP,
                latest.HeartRate,
                latest.RespiratoryRate,
                latest.TemperatureCelsius,
                latest.OxygenSaturation,
                latest.HeightCm,
                latest.WeightKg,
                latest.Bmi,
                latest.BloodGlucoseMgDl,
                latest.Notes
            ));
        }

        public async Task<Result<VitalSignsResponse>> RecordVitalSignsAsync(Guid patientId, string staffUserId, RecordVitalSignsRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<VitalSignsResponse>(PatientMedicalErrors.PatientNotFound);
            }

            var staffUser = await _context.Users.FindAsync(staffUserId);

            var vitals = new VitalSigns
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                AppointmentId = request.AppointmentId,
                RecordedByStaffId = staffUserId,
                RecordedAt = DateTime.UtcNow,
                SystolicBP = request.SystolicBP,
                DiastolicBP = request.DiastolicBP,
                HeartRate = request.HeartRate,
                RespiratoryRate = request.RespiratoryRate,
                TemperatureCelsius = request.TemperatureCelsius,
                OxygenSaturation = request.OxygenSaturation,
                HeightCm = request.HeightCm,
                WeightKg = request.WeightKg,
                BloodGlucoseMgDl = request.BloodGlucoseMgDl,
                Notes = request.Notes?.Trim()
            };

            await _context.VitalSignsRecords.AddAsync(vitals, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new VitalSignsResponse(
                vitals.Id,
                vitals.PatientId,
                vitals.AppointmentId,
                vitals.RecordedByStaffId,
                staffUser?.FullName,
                vitals.RecordedAt,
                vitals.SystolicBP,
                vitals.DiastolicBP,
                vitals.HeartRate,
                vitals.RespiratoryRate,
                vitals.TemperatureCelsius,
                vitals.OxygenSaturation,
                vitals.HeightCm,
                vitals.WeightKg,
                vitals.Bmi,
                vitals.BloodGlucoseMgDl,
                vitals.Notes
            ));
        }

        #endregion

        #region Patient Documents

        public async Task<Result<IReadOnlyList<PatientDocumentResponse>>> GetDocumentsAsync(Guid patientId, DocumentCategory? category = null, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<PatientDocumentResponse>>(PatientMedicalErrors.PatientNotFound);
            }

            var query = _context.PatientDocuments
                .Where(d => d.PatientId == patientId)
                .Include(d => d.UploadedByUser)
                .AsQueryable();

            if (category.HasValue)
            {
                query = query.Where(d => d.Category == category.Value);
            }

            var docs = await query
                .OrderByDescending(d => d.CreatedOn)
                .Select(d => new PatientDocumentResponse(
                    d.Id,
                    d.PatientId,
                    d.Title,
                    d.Category,
                    d.FileName,
                    d.ContentType,
                    d.FileSizeBytes,
                    d.UploadedByUserId,
                    d.UploadedByUser != null ? d.UploadedByUser.FullName : null,
                    d.CreatedOn,
                    d.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<PatientDocumentResponse>>(docs);
        }

        public async Task<Result<PatientDocumentResponse>> UploadDocumentAsync(Guid patientId, string staffUserId, UploadPatientDocumentRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<PatientDocumentResponse>(PatientMedicalErrors.PatientNotFound);
            }

            var file = request.File;
            if (file == null || file.Length == 0)
            {
                return Result.Failure<PatientDocumentResponse>(PatientMedicalErrors.InvalidDocumentFile);
            }

            var uploadFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "patient-documents");
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var ext = Path.GetExtension(file.FileName);
            var storedName = $"{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadFolder, storedName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            var staffUser = await _context.Users.FindAsync(staffUserId);

            var doc = new PatientDocument
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                Title = request.Title.Trim(),
                Category = request.Category,
                FileName = Path.GetFileName(file.FileName),
                StoredFileName = storedName,
                ContentType = file.ContentType,
                FileSizeBytes = file.Length,
                StoragePath = filePath,
                UploadedByUserId = staffUserId,
                Notes = request.Notes?.Trim()
            };

            await _context.PatientDocuments.AddAsync(doc, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientDocumentResponse(
                doc.Id,
                doc.PatientId,
                doc.Title,
                doc.Category,
                doc.FileName,
                doc.ContentType,
                doc.FileSizeBytes,
                doc.UploadedByUserId,
                staffUser?.FullName,
                doc.CreatedOn,
                doc.Notes
            ));
        }

        public async Task<Result<(byte[] Bytes, string ContentType, string FileName)>> DownloadDocumentAsync(Guid patientId, Guid documentId, CancellationToken cancellationToken = default)
        {
            var doc = await _context.PatientDocuments
                .FirstOrDefaultAsync(d => d.Id == documentId && d.PatientId == patientId, cancellationToken);

            if (doc == null)
            {
                return Result.Failure<(byte[] Bytes, string ContentType, string FileName)>(PatientMedicalErrors.DocumentNotFound);
            }

            if (!File.Exists(doc.StoragePath))
            {
                return Result.Failure<(byte[] Bytes, string ContentType, string FileName)>(PatientMedicalErrors.DocumentNotFound);
            }

            var bytes = await File.ReadAllBytesAsync(doc.StoragePath, cancellationToken);
            return Result.Success((bytes, doc.ContentType, doc.FileName));
        }

        public async Task<Result> DeleteDocumentAsync(Guid patientId, Guid documentId, CancellationToken cancellationToken = default)
        {
            var doc = await _context.PatientDocuments
                .FirstOrDefaultAsync(d => d.Id == documentId && d.PatientId == patientId, cancellationToken);

            if (doc == null)
            {
                return Result.Failure(PatientMedicalErrors.DocumentNotFound);
            }

            doc.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        #endregion

        private static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
