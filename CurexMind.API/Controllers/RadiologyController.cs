using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Radiology;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/radiology")]
    [ApiController]
    public class RadiologyController : ControllerBase
    {
        private readonly IRadiologyService _radiologyService;
        private readonly IValidator<ScheduleRadiologyStudyRequest> _scheduleValidator;
        private readonly IValidator<AcquireStudyRequest> _acquireValidator;
        private readonly IValidator<CreateRadiologyReportRequest> _reportValidator;
        private readonly IValidator<AddRadiologyAddendumRequest> _addendumValidator;
        private readonly IValidator<AcknowledgeCriticalImagingAlertRequest> _criticalAlertValidator;

        public RadiologyController(
            IRadiologyService radiologyService,
            IValidator<ScheduleRadiologyStudyRequest> scheduleValidator,
            IValidator<AcquireStudyRequest> acquireValidator,
            IValidator<CreateRadiologyReportRequest> reportValidator,
            IValidator<AddRadiologyAddendumRequest> addendumValidator,
            IValidator<AcknowledgeCriticalImagingAlertRequest> criticalAlertValidator)
        {
            _radiologyService = radiologyService;
            _scheduleValidator = scheduleValidator;
            _acquireValidator = acquireValidator;
            _reportValidator = reportValidator;
            _addendumValidator = addendumValidator;
            _criticalAlertValidator = criticalAlertValidator;
        }

        [HttpPost("studies")]
        [Authorize]
        [HasPermission(Permissions.Radiology.ScheduleStudy)]
        [ProducesResponseType(typeof(RadiologyStudyResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ScheduleStudy([FromBody] ScheduleRadiologyStudyRequest request, CancellationToken cancellationToken)
        {
            var validation = await _scheduleValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _radiologyService.ScheduleStudyAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetStudyById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet("studies/worklist")]
        [Authorize]
        [HasPermission(Permissions.Radiology.View)]
        [ProducesResponseType(typeof(IReadOnlyList<RadiologyStudyResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetModalityWorklist([FromQuery] ModalityWorklistFilterRequest filter, CancellationToken cancellationToken)
        {
            var result = await _radiologyService.GetModalityWorklistAsync(filter, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("studies/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Radiology.View)]
        [ProducesResponseType(typeof(RadiologyStudyResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudyById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _radiologyService.GetStudyByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("studies/{id:guid}/acquire")]
        [Authorize]
        [HasPermission(Permissions.Radiology.AcquireStudy)]
        [ProducesResponseType(typeof(RadiologyStudyResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AcquireStudy(Guid id, [FromBody] AcquireStudyRequest request, CancellationToken cancellationToken)
        {
            var validation = await _acquireValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _radiologyService.AcquireStudyAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("studies/{id:guid}/report")]
        [Authorize]
        [HasPermission(Permissions.Radiology.Report)]
        [ProducesResponseType(typeof(RadiologyReportResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateReport(Guid id, [FromBody] CreateRadiologyReportRequest request, CancellationToken cancellationToken)
        {
            var validation = await _reportValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _radiologyService.CreateReportAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("studies/{id:guid}/report")]
        [Authorize]
        [HasPermission(Permissions.Radiology.View)]
        [ProducesResponseType(typeof(RadiologyReportResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReport(Guid id, CancellationToken cancellationToken)
        {
            var result = await _radiologyService.GetReportAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("reports/{reportId:guid}/addendum")]
        [Authorize]
        [HasPermission(Permissions.Radiology.Addendum)]
        [ProducesResponseType(typeof(RadiologyReportAddendumResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAddendum(Guid reportId, [FromBody] AddRadiologyAddendumRequest request, CancellationToken cancellationToken)
        {
            var validation = await _addendumValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _radiologyService.AddReportAddendumAsync(reportId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("studies/{id:guid}/acknowledge-critical")]
        [Authorize]
        [HasPermission(Permissions.Radiology.AcknowledgeCritical)]
        [ProducesResponseType(typeof(RadiologyCriticalAlertResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AcknowledgeCriticalAlert(Guid id, [FromBody] AcknowledgeCriticalImagingAlertRequest request, CancellationToken cancellationToken)
        {
            var validation = await _criticalAlertValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _radiologyService.AcknowledgeCriticalAlertAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("studies/{id:guid}/critical-alert")]
        [Authorize]
        [HasPermission(Permissions.Radiology.View)]
        [ProducesResponseType(typeof(RadiologyCriticalAlertResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCriticalAlert(Guid id, CancellationToken cancellationToken)
        {
            var result = await _radiologyService.GetCriticalAlertAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("studies/{id:guid}/report/print")]
        [Authorize]
        [HasPermission(Permissions.Radiology.PrintReport)]
        [ProducesResponseType(typeof(RadiologyReportPrintResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> PrintReport(Guid id, CancellationToken cancellationToken)
        {
            var result = await _radiologyService.GeneratePrintableReportAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
