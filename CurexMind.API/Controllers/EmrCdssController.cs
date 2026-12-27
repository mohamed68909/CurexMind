using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.EMR;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/emr")]
    [ApiController]
    public class EmrCdssController : ControllerBase
    {
        private readonly IEmrCdssService _emrService;
        private readonly IValidator<CreateClinicalProblemRequest> _problemValidator;
        private readonly IValidator<EvaluateCdssRulesRequest> _cdssValidator;
        private readonly IValidator<AcknowledgeCdssAlertRequest> _acknowledgeValidator;
        private readonly IValidator<CreateChronicCarePlanRequest> _carePlanValidator;
        private readonly IValidator<CreateSbarHandoverRequest> _handoverValidator;

        public EmrCdssController(
            IEmrCdssService emrService,
            IValidator<CreateClinicalProblemRequest> problemValidator,
            IValidator<EvaluateCdssRulesRequest> cdssValidator,
            IValidator<AcknowledgeCdssAlertRequest> acknowledgeValidator,
            IValidator<CreateChronicCarePlanRequest> carePlanValidator,
            IValidator<CreateSbarHandoverRequest> handoverValidator)
        {
            _emrService = emrService;
            _problemValidator = problemValidator;
            _cdssValidator = cdssValidator;
            _acknowledgeValidator = acknowledgeValidator;
            _carePlanValidator = carePlanValidator;
            _handoverValidator = handoverValidator;
        }

        [HttpGet("patients/{patientId:guid}/timeline")]
        [Authorize]
        [HasPermission(Permissions.Emr.ViewTimeline)]
        [ProducesResponseType(typeof(LongitudinalPatientTimelineResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTimeline(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _emrService.GetLongitudinalTimelineAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/cdss/evaluate")]
        [Authorize]
        [HasPermission(Permissions.Emr.CdssEvaluate)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientCdssAlertResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> EvaluateCdss(Guid patientId, [FromBody] EvaluateCdssRulesRequest request, CancellationToken cancellationToken)
        {
            var validation = await _cdssValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emrService.EvaluateCdssRulesAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("cdss/alerts/{alertId:guid}/acknowledge")]
        [Authorize]
        [HasPermission(Permissions.Emr.CdssAcknowledge)]
        [ProducesResponseType(typeof(PatientCdssAlertResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> AcknowledgeAlert(Guid alertId, [FromBody] AcknowledgeCdssAlertRequest request, CancellationToken cancellationToken)
        {
            var validation = await _acknowledgeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emrService.AcknowledgeCdssAlertAsync(alertId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/cdss/pending-alerts")]
        [Authorize]
        [HasPermission(Permissions.Emr.ViewTimeline)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientCdssAlertResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingAlerts(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _emrService.GetPendingAlertsForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/problems")]
        [Authorize]
        [HasPermission(Permissions.Emr.ManageProblems)]
        [ProducesResponseType(typeof(ClinicalProblemResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddProblem(Guid patientId, [FromBody] CreateClinicalProblemRequest request, CancellationToken cancellationToken)
        {
            var validation = await _problemValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emrService.AddProblemAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/problems")]
        [Authorize]
        [HasPermission(Permissions.Emr.ViewTimeline)]
        [ProducesResponseType(typeof(IReadOnlyList<ClinicalProblemResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProblems(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _emrService.GetProblemsForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("problems/{problemId:guid}/resolve")]
        [Authorize]
        [HasPermission(Permissions.Emr.ManageProblems)]
        [ProducesResponseType(typeof(ClinicalProblemResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ResolveProblem(Guid problemId, [FromBody] ResolveClinicalProblemRequest request, CancellationToken cancellationToken)
        {
            var result = await _emrService.ResolveProblemAsync(problemId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/care-plans")]
        [Authorize]
        [HasPermission(Permissions.Emr.ManageCarePlans)]
        [ProducesResponseType(typeof(ChronicCarePlanResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCarePlan(Guid patientId, [FromBody] CreateChronicCarePlanRequest request, CancellationToken cancellationToken)
        {
            var validation = await _carePlanValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emrService.CreateCarePlanAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/care-plans")]
        [Authorize]
        [HasPermission(Permissions.Emr.ViewTimeline)]
        [ProducesResponseType(typeof(IReadOnlyList<ChronicCarePlanResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCarePlans(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _emrService.GetCarePlansForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/handovers/sbar")]
        [Authorize]
        [HasPermission(Permissions.Emr.HandoverSbar)]
        [ProducesResponseType(typeof(ClinicalHandoverSbarResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateSbarHandover(Guid patientId, [FromBody] CreateSbarHandoverRequest request, CancellationToken cancellationToken)
        {
            var validation = await _handoverValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _emrService.CreateSbarHandoverAsync(patientId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/handovers/sbar")]
        [Authorize]
        [HasPermission(Permissions.Emr.ViewTimeline)]
        [ProducesResponseType(typeof(IReadOnlyList<ClinicalHandoverSbarResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSbarHandovers(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _emrService.GetSbarHandoversForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/longitudinal-record/export")]
        [Authorize]
        [HasPermission(Permissions.Emr.ExportDossier)]
        [ProducesResponseType(typeof(LongitudinalRecordPrintResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportLongitudinalRecord(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _emrService.GenerateLongitudinalRecordPrintAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/screen-medications")]
        [Authorize]
        [HasPermission(Permissions.Emr.CdssEvaluate)]
        [ProducesResponseType(typeof(RealTimeMedicationScreeningResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ScreenMedications(Guid patientId, [FromBody] ScreenCandidateMedicationsRequest request, CancellationToken cancellationToken)
        {
            var result = await _emrService.ScreenCandidateMedicationsAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
