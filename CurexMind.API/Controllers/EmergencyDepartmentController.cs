using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Emergency;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/emergency")]
    [ApiController]
    public class EmergencyDepartmentController : ControllerBase
    {
        private readonly IEmergencyDepartmentService _emergencyService;
        private readonly IValidator<RegisterEmergencyVisitRequest> _registerValidator;
        private readonly IValidator<RecordTriageAssessmentRequest> _triageValidator;
        private readonly IValidator<CreateStatOrderRequest> _statOrderValidator;
        private readonly IValidator<ActivateEmergencyCodeRequest> _codeValidator;
        private readonly IValidator<ExecuteDispositionRequest> _dispositionValidator;

        public EmergencyDepartmentController(
            IEmergencyDepartmentService emergencyService,
            IValidator<RegisterEmergencyVisitRequest> registerValidator,
            IValidator<RecordTriageAssessmentRequest> triageValidator,
            IValidator<CreateStatOrderRequest> statOrderValidator,
            IValidator<ActivateEmergencyCodeRequest> codeValidator,
            IValidator<ExecuteDispositionRequest> dispositionValidator)
        {
            _emergencyService = emergencyService;
            _registerValidator = registerValidator;
            _triageValidator = triageValidator;
            _statOrderValidator = statOrderValidator;
            _codeValidator = codeValidator;
            _dispositionValidator = dispositionValidator;
        }

        [HttpPost("visits/register")]
        [Authorize]
        [HasPermission(Permissions.Emergency.Register)]
        [ProducesResponseType(typeof(EmergencyVisitResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterVisit([FromBody] RegisterEmergencyVisitRequest request, CancellationToken cancellationToken)
        {
            var validation = await _registerValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emergencyService.RegisterVisitAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetVisitById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet("visits/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Emergency.View)]
        [ProducesResponseType(typeof(EmergencyVisitResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetVisitById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _emergencyService.GetVisitByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("tracking-board")]
        [Authorize]
        [HasPermission(Permissions.Emergency.View)]
        [ProducesResponseType(typeof(IReadOnlyList<EmergencyVisitResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTrackingBoard([FromQuery] EmergencyTrackingBoardFilterRequest filter, CancellationToken cancellationToken)
        {
            var result = await _emergencyService.GetTrackingBoardAsync(filter, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("visits/{id:guid}/triage")]
        [Authorize]
        [HasPermission(Permissions.Emergency.Triage)]
        [ProducesResponseType(typeof(EmergencyTriageAssessmentResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordTriage(Guid id, [FromBody] RecordTriageAssessmentRequest request, CancellationToken cancellationToken)
        {
            var validation = await _triageValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _emergencyService.RecordTriageAssessmentAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("visits/{id:guid}/stat-orders")]
        [Authorize]
        [HasPermission(Permissions.Emergency.OrderStat)]
        [ProducesResponseType(typeof(EmergencyStatOrderResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateStatOrder(Guid id, [FromBody] CreateStatOrderRequest request, CancellationToken cancellationToken)
        {
            var validation = await _statOrderValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emergencyService.CreateStatOrderAsync(id, null, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("stat-orders/{orderId:guid}/execute")]
        [Authorize]
        [HasPermission(Permissions.Emergency.ExecuteStat)]
        [ProducesResponseType(typeof(EmergencyStatOrderResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExecuteStatOrder(Guid orderId, [FromBody] ExecuteStatOrderRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _emergencyService.ExecuteStatOrderAsync(orderId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("visits/{id:guid}/code-activations")]
        [Authorize]
        [HasPermission(Permissions.Emergency.CodeTeam)]
        [ProducesResponseType(typeof(EmergencyCodeActivationResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActivateCodeTeam(Guid id, [FromBody] ActivateEmergencyCodeRequest request, CancellationToken cancellationToken)
        {
            var validation = await _codeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _emergencyService.ActivateCodeTeamAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("visits/{id:guid}/disposition")]
        [Authorize]
        [HasPermission(Permissions.Emergency.Disposition)]
        [ProducesResponseType(typeof(EmergencyVisitResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExecuteDisposition(Guid id, [FromBody] ExecuteDispositionRequest request, CancellationToken cancellationToken)
        {
            var validation = await _dispositionValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _emergencyService.ExecuteDispositionAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("visits/{id:guid}/summary/print")]
        [Authorize]
        [HasPermission(Permissions.Emergency.PrintSummary)]
        [ProducesResponseType(typeof(EmergencyPrintableSummaryResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> PrintSummary(Guid id, CancellationToken cancellationToken)
        {
            var result = await _emergencyService.GeneratePrintableSummaryAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
