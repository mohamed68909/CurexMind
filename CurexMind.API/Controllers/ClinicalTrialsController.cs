using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.ClinicalTrials;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class ClinicalTrialsController : ControllerBase
    {
        private readonly IClinicalTrialsAndBiobankService _trialService;
        private readonly IValidator<CreateProtocolRequest> _protocolValidator;
        private readonly IValidator<AddStudyArmRequest> _armValidator;
        private readonly IValidator<EnrollSubjectRequest> _enrollValidator;
        private readonly IValidator<ReportAdverseEventRequest> _aeValidator;
        private readonly IValidator<RegisterBioSpecimenRequest> _bioValidator;

        public ClinicalTrialsController(
            IClinicalTrialsAndBiobankService trialService,
            IValidator<CreateProtocolRequest> protocolValidator,
            IValidator<AddStudyArmRequest> armValidator,
            IValidator<EnrollSubjectRequest> enrollValidator,
            IValidator<ReportAdverseEventRequest> aeValidator,
            IValidator<RegisterBioSpecimenRequest> bioValidator)
        {
            _trialService = trialService;
            _protocolValidator = protocolValidator;
            _armValidator = armValidator;
            _enrollValidator = enrollValidator;
            _aeValidator = aeValidator;
            _bioValidator = bioValidator;
        }

        #region Trial Protocols & Study Arms

        [HttpPost("trials/protocols")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.ManageProtocols)]
        [ProducesResponseType(typeof(ProtocolResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProtocol([FromBody] CreateProtocolRequest request, CancellationToken cancellationToken)
        {
            var validation = await _protocolValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _trialService.CreateProtocolAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetProtocolById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet("trials/protocols")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.View)]
        [ProducesResponseType(typeof(IReadOnlyList<ProtocolResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProtocols(CancellationToken cancellationToken)
        {
            var result = await _trialService.GetAllProtocolsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("trials/protocols/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.View)]
        [ProducesResponseType(typeof(ProtocolResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProtocolById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _trialService.GetProtocolByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("trials/protocols/{id:guid}/arms")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.ManageProtocols)]
        [ProducesResponseType(typeof(StudyArmResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddStudyArm(Guid id, [FromBody] AddStudyArmRequest request, CancellationToken cancellationToken)
        {
            var validation = await _armValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _trialService.AddStudyArmAsync(id, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        #endregion

        #region Subject Enrollment, e-Consent & Randomization

        [HttpPost("trials/subjects/enroll")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.EnrollSubjects)]
        [ProducesResponseType(typeof(SubjectEnrollmentResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> EnrollSubject([FromBody] EnrollSubjectRequest request, CancellationToken cancellationToken)
        {
            var validation = await _enrollValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _trialService.EnrollSubjectAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("trials/subjects/{id:guid}/randomize")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.EnrollSubjects)]
        [ProducesResponseType(typeof(SubjectEnrollmentResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> RandomizeSubject(Guid id, CancellationToken cancellationToken)
        {
            var result = await _trialService.RandomizeSubjectAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("trials/protocols/{id:guid}/subjects")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.View)]
        [ProducesResponseType(typeof(IReadOnlyList<SubjectEnrollmentResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubjectsForProtocol(Guid id, CancellationToken cancellationToken)
        {
            var result = await _trialService.GetSubjectsForProtocolAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Adverse Events & Safety Reporting

        [HttpPost("trials/adverse-events")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.ReportSafetyEvents)]
        [ProducesResponseType(typeof(AdverseEventResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> ReportAdverseEvent([FromBody] ReportAdverseEventRequest request, CancellationToken cancellationToken)
        {
            var validation = await _aeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _trialService.ReportAdverseEventAsync(request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("trials/protocols/{id:guid}/adverse-events")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.View)]
        [ProducesResponseType(typeof(IReadOnlyList<AdverseEventResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdverseEventsForProtocol(Guid id, CancellationToken cancellationToken)
        {
            var result = await _trialService.GetAdverseEventsForProtocolAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Biobanking Specimen Registry

        [HttpPost("biobank/samples")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.ManageBiobank)]
        [ProducesResponseType(typeof(BioSpecimenResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> RegisterBioSpecimen([FromBody] RegisterBioSpecimenRequest request, CancellationToken cancellationToken)
        {
            var validation = await _bioValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _trialService.RegisterBioSpecimenAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("biobank/samples/{barcode}")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.ManageBiobank)]
        [ProducesResponseType(typeof(BioSpecimenResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBioSpecimenByBarcode(string barcode, CancellationToken cancellationToken)
        {
            var result = await _trialService.GetBioSpecimenByBarcodeAsync(barcode, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("biobank/samples/{id:guid}/checkout")]
        [Authorize]
        [HasPermission(Permissions.ClinicalTrials.ManageBiobank)]
        [ProducesResponseType(typeof(BioSpecimenResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckoutBioSpecimen(Guid id, [FromBody] CheckoutBioSpecimenRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _trialService.CheckoutBioSpecimenAsync(id, request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
