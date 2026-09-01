using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Quality;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/quality")]
    [ApiController]
    public class QualityAndSafetyController : ControllerBase
    {
        private readonly IQualityAndSafetyService _qualityService;
        private readonly IValidator<ReportSafetyIncidentRequest> _incidentValidator;
        private readonly IValidator<AddRcaRequest> _rcaValidator;
        private readonly IValidator<AddCapaRequest> _capaValidator;
        private readonly IValidator<CreateHaiRecordRequest> _haiValidator;
        private readonly IValidator<RequestAspPreAuthRequest> _aspValidator;
        private readonly IValidator<CreateQualityAuditRequest> _auditValidator;

        public QualityAndSafetyController(
            IQualityAndSafetyService qualityService,
            IValidator<ReportSafetyIncidentRequest> incidentValidator,
            IValidator<AddRcaRequest> rcaValidator,
            IValidator<AddCapaRequest> capaValidator,
            IValidator<CreateHaiRecordRequest> haiValidator,
            IValidator<RequestAspPreAuthRequest> aspValidator,
            IValidator<CreateQualityAuditRequest> auditValidator)
        {
            _qualityService = qualityService;
            _incidentValidator = incidentValidator;
            _rcaValidator = rcaValidator;
            _capaValidator = capaValidator;
            _haiValidator = haiValidator;
            _aspValidator = aspValidator;
            _auditValidator = auditValidator;
        }

        #region Patient Safety Incidents & RCA/CAPA

        [HttpPost("incidents")]
        [Authorize]
        [HasPermission(Permissions.Quality.ReportIncident)]
        [ProducesResponseType(typeof(SafetyIncidentResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> ReportIncident([FromBody] ReportSafetyIncidentRequest request, CancellationToken cancellationToken)
        {
            var validation = await _incidentValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _qualityService.ReportIncidentAsync(request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("incidents")]
        [Authorize]
        [HasPermission(Permissions.Quality.View)]
        [ProducesResponseType(typeof(IReadOnlyList<SafetyIncidentResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetIncidents(CancellationToken cancellationToken)
        {
            var result = await _qualityService.GetIncidentsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("incidents/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Quality.View)]
        [ProducesResponseType(typeof(SafetyIncidentResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetIncidentById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _qualityService.GetIncidentByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("incidents/{id:guid}/rca")]
        [Authorize]
        [HasPermission(Permissions.Quality.ManageRcaCapa)]
        [ProducesResponseType(typeof(IncidentRcaResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddRca(Guid id, [FromBody] AddRcaRequest request, CancellationToken cancellationToken)
        {
            var validation = await _rcaValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _qualityService.AddRcaAsync(id, request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("incidents/{id:guid}/capa")]
        [Authorize]
        [HasPermission(Permissions.Quality.ManageRcaCapa)]
        [ProducesResponseType(typeof(IncidentCapaResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddCapa(Guid id, [FromBody] AddCapaRequest request, CancellationToken cancellationToken)
        {
            var validation = await _capaValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _qualityService.AddCapaActionAsync(id, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("capa/{id:guid}/implement")]
        [Authorize]
        [HasPermission(Permissions.Quality.ManageRcaCapa)]
        [ProducesResponseType(typeof(IncidentCapaResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ImplementCapa(Guid id, [FromBody] ImplementCapaRequest request, CancellationToken cancellationToken)
        {
            var result = await _qualityService.ImplementCapaActionAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region HAI Surveillance

        [HttpPost("hai/surveillance")]
        [Authorize]
        [HasPermission(Permissions.Quality.ManageHai)]
        [ProducesResponseType(typeof(HaiRecordResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateHaiRecord([FromBody] CreateHaiRecordRequest request, CancellationToken cancellationToken)
        {
            var validation = await _haiValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _qualityService.CreateHaiRecordAsync(request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("hai/surveillance")]
        [Authorize]
        [HasPermission(Permissions.Quality.View)]
        [ProducesResponseType(typeof(IReadOnlyList<HaiRecordResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHaiRecords(CancellationToken cancellationToken)
        {
            var result = await _qualityService.GetHaiRecordsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Antimicrobial Stewardship Program (ASP)

        [HttpPost("asp/pre-auths")]
        [Authorize]
        [HasPermission(Permissions.Quality.ManageAsp)]
        [ProducesResponseType(typeof(AspPreAuthResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> RequestAspPreAuth([FromBody] RequestAspPreAuthRequest request, CancellationToken cancellationToken)
        {
            var validation = await _aspValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _qualityService.RequestAspPreAuthAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("asp/pre-auths/{id:guid}/review")]
        [Authorize]
        [HasPermission(Permissions.Quality.ManageAsp)]
        [ProducesResponseType(typeof(AspPreAuthResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ReviewAspPreAuth(Guid id, [FromBody] ReviewAspPreAuthRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _qualityService.ReviewAspPreAuthAsync(id, request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("asp/pre-auths")]
        [Authorize]
        [HasPermission(Permissions.Quality.View)]
        [ProducesResponseType(typeof(IReadOnlyList<AspPreAuthResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAspPreAuths(CancellationToken cancellationToken)
        {
            var result = await _qualityService.GetAspPreAuthsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Clinical Quality Audits

        [HttpPost("audits")]
        [Authorize]
        [HasPermission(Permissions.Quality.PerformAudit)]
        [ProducesResponseType(typeof(QualityAuditResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> RecordAudit([FromBody] CreateQualityAuditRequest request, CancellationToken cancellationToken)
        {
            var validation = await _auditValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _qualityService.RecordQualityAuditAsync(request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("audits")]
        [Authorize]
        [HasPermission(Permissions.Quality.View)]
        [ProducesResponseType(typeof(IReadOnlyList<QualityAuditResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAudits(CancellationToken cancellationToken)
        {
            var result = await _qualityService.GetQualityAuditsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
