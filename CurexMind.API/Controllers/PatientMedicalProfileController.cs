using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Enums;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/patients/{patientId:guid}")]
    [ApiController]
    public class PatientMedicalProfileController : ControllerBase
    {
        private readonly IPatientMedicalProfileService _profileService;
        private readonly IValidator<CreateEmergencyContactRequest> _createEmergencyValidator;
        private readonly IValidator<UpdateEmergencyContactRequest> _updateEmergencyValidator;
        private readonly IValidator<CreatePatientAllergyRequest> _allergyValidator;
        private readonly IValidator<CreatePatientConditionRequest> _createConditionValidator;
        private readonly IValidator<UpdatePatientConditionRequest> _updateConditionValidator;
        private readonly IValidator<RecordVitalSignsRequest> _vitalsValidator;
        private readonly IValidator<UploadPatientDocumentRequest> _documentValidator;

        public PatientMedicalProfileController(
            IPatientMedicalProfileService profileService,
            IValidator<CreateEmergencyContactRequest> createEmergencyValidator,
            IValidator<UpdateEmergencyContactRequest> updateEmergencyValidator,
            IValidator<CreatePatientAllergyRequest> allergyValidator,
            IValidator<CreatePatientConditionRequest> createConditionValidator,
            IValidator<UpdatePatientConditionRequest> updateConditionValidator,
            IValidator<RecordVitalSignsRequest> vitalsValidator,
            IValidator<UploadPatientDocumentRequest> documentValidator)
        {
            _profileService = profileService;
            _createEmergencyValidator = createEmergencyValidator;
            _updateEmergencyValidator = updateEmergencyValidator;
            _allergyValidator = allergyValidator;
            _createConditionValidator = createConditionValidator;
            _updateConditionValidator = updateConditionValidator;
            _vitalsValidator = vitalsValidator;
            _documentValidator = documentValidator;
        }

        #region Aggregated Medical Profile

        [HttpGet("medical-profile")]
        [Authorize]
        [HasPermission(Permissions.Patients.ViewMedicalHistory)]
        [ProducesResponseType(typeof(PatientMedicalProfileResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicalProfile(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetMedicalProfileAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Emergency Contacts

        [HttpGet("emergency-contacts")]
        [Authorize]
        [HasPermission(Permissions.Patients.View)]
        [ProducesResponseType(typeof(IReadOnlyList<EmergencyContactResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEmergencyContacts(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetEmergencyContactsAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("emergency-contacts")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(typeof(EmergencyContactResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddEmergencyContact(Guid patientId, [FromBody] CreateEmergencyContactRequest request, CancellationToken cancellationToken)
        {
            var validation = await _createEmergencyValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _profileService.AddEmergencyContactAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetEmergencyContacts), new { patientId }, result.Value) : result.ToProblem();
        }

        [HttpPut("emergency-contacts/{contactId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(typeof(EmergencyContactResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEmergencyContact(Guid patientId, Guid contactId, [FromBody] UpdateEmergencyContactRequest request, CancellationToken cancellationToken)
        {
            var validation = await _updateEmergencyValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _profileService.UpdateEmergencyContactAsync(patientId, contactId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("emergency-contacts/{contactId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEmergencyContact(Guid patientId, Guid contactId, CancellationToken cancellationToken)
        {
            var result = await _profileService.DeleteEmergencyContactAsync(patientId, contactId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        #endregion

        #region Allergies

        [HttpGet("allergies")]
        [Authorize]
        [HasPermission(Permissions.Patients.ViewMedicalHistory)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientAllergyResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllergies(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetAllergiesAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("allergies")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(typeof(PatientAllergyResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAllergy(Guid patientId, [FromBody] CreatePatientAllergyRequest request, CancellationToken cancellationToken)
        {
            var validation = await _allergyValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _profileService.AddAllergyAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetAllergies), new { patientId }, result.Value) : result.ToProblem();
        }

        [HttpDelete("allergies/{allergyId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAllergy(Guid patientId, Guid allergyId, CancellationToken cancellationToken)
        {
            var result = await _profileService.DeleteAllergyAsync(patientId, allergyId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        #endregion

        #region Chronic Conditions

        [HttpGet("conditions")]
        [Authorize]
        [HasPermission(Permissions.Patients.ViewMedicalHistory)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientConditionResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetConditions(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetConditionsAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("conditions")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(typeof(PatientConditionResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddCondition(Guid patientId, [FromBody] CreatePatientConditionRequest request, CancellationToken cancellationToken)
        {
            var validation = await _createConditionValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _profileService.AddConditionAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetConditions), new { patientId }, result.Value) : result.ToProblem();
        }

        [HttpPut("conditions/{conditionId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(typeof(PatientConditionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCondition(Guid patientId, Guid conditionId, [FromBody] UpdatePatientConditionRequest request, CancellationToken cancellationToken)
        {
            var validation = await _updateConditionValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _profileService.UpdateConditionAsync(patientId, conditionId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("conditions/{conditionId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageMedicalHistory)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCondition(Guid patientId, Guid conditionId, CancellationToken cancellationToken)
        {
            var result = await _profileService.DeleteConditionAsync(patientId, conditionId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        #endregion

        #region Vital Signs

        [HttpGet("vitals")]
        [Authorize]
        [HasPermission(Permissions.Patients.ViewMedicalHistory)]
        [ProducesResponseType(typeof(IReadOnlyList<VitalSignsResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVitalSignsHistory(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetVitalSignsHistoryAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("vitals/latest")]
        [Authorize]
        [HasPermission(Permissions.Patients.ViewMedicalHistory)]
        [ProducesResponseType(typeof(VitalSignsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestVitalSigns(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetLatestVitalSignsAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("vitals")]
        [Authorize]
        [HasPermission(Permissions.Patients.RecordVitals)]
        [ProducesResponseType(typeof(VitalSignsResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordVitalSigns(Guid patientId, [FromBody] RecordVitalSignsRequest request, CancellationToken cancellationToken)
        {
            var validation = await _vitalsValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _profileService.RecordVitalSignsAsync(patientId, userId, request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetLatestVitalSigns), new { patientId }, result.Value) : result.ToProblem();
        }

        #endregion

        #region Patient Documents

        [HttpGet("documents")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageDocuments)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientDocumentResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDocuments(Guid patientId, [FromQuery] DocumentCategory? category, CancellationToken cancellationToken)
        {
            var result = await _profileService.GetDocumentsAsync(patientId, category, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("documents")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageDocuments)]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(PatientDocumentResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadDocument(Guid patientId, [FromForm] UploadPatientDocumentRequest request, CancellationToken cancellationToken)
        {
            var validation = await _documentValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _profileService.UploadDocumentAsync(patientId, userId, request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetDocuments), new { patientId }, result.Value) : result.ToProblem();
        }

        [HttpGet("documents/{documentId:guid}/download")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageDocuments)]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadDocument(Guid patientId, Guid documentId, CancellationToken cancellationToken)
        {
            var result = await _profileService.DownloadDocumentAsync(patientId, documentId, cancellationToken);
            if (!result.IsSuccess)
            {
                return result.ToProblem();
            }

            return File(result.Value.Bytes, result.Value.ContentType, result.Value.FileName);
        }

        [HttpDelete("documents/{documentId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Patients.ManageDocuments)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDocument(Guid patientId, Guid documentId, CancellationToken cancellationToken)
        {
            var result = await _profileService.DeleteDocumentAsync(patientId, documentId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        #endregion
    }
}
