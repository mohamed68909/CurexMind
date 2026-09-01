using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Surgery;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/surgeries")]
    [ApiController]
    public class SurgeryController : ControllerBase
    {
        private readonly ISurgeryService _surgeryService;
        private readonly IValidator<BookSurgeryRequest> _bookValidator;
        private readonly IValidator<CreatePreOpEvaluationRequest> _preOpValidator;
        private readonly IValidator<CreateIntraOpLogRequest> _intraOpValidator;
        private readonly IValidator<CreatePacuRecordRequest> _pacuValidator;
        private readonly IValidator<CreateOperativeReportRequest> _operativeReportValidator;
        private readonly IValidator<AddSurgicalConsumableRequest> _consumableValidator;

        public SurgeryController(
            ISurgeryService surgeryService,
            IValidator<BookSurgeryRequest> bookValidator,
            IValidator<CreatePreOpEvaluationRequest> preOpValidator,
            IValidator<CreateIntraOpLogRequest> intraOpValidator,
            IValidator<CreatePacuRecordRequest> pacuValidator,
            IValidator<CreateOperativeReportRequest> operativeReportValidator,
            IValidator<AddSurgicalConsumableRequest> consumableValidator)
        {
            _surgeryService = surgeryService;
            _bookValidator = bookValidator;
            _preOpValidator = preOpValidator;
            _intraOpValidator = intraOpValidator;
            _pacuValidator = pacuValidator;
            _operativeReportValidator = operativeReportValidator;
            _consumableValidator = consumableValidator;
        }

        [HttpPost("bookings")]
        [Authorize]
        [HasPermission(Permissions.Surgery.Book)]
        [ProducesResponseType(typeof(SurgeryBookingResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BookSurgery([FromBody] BookSurgeryRequest request, CancellationToken cancellationToken)
        {
            var validation = await _bookValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _surgeryService.BookSurgeryAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetSurgeryBookingById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet("bookings/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(SurgeryBookingResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSurgeryBookingById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetSurgeryBookingByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("theaters/schedule")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(IReadOnlyList<OrTheaterScheduleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrTheaterSchedules([FromQuery] DateTime? date, [FromQuery] Guid? roomId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetOrTheaterSchedulesAsync(date, roomId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/pre-op")]
        [Authorize]
        [HasPermission(Permissions.Surgery.PreOp)]
        [ProducesResponseType(typeof(PreOpEvaluationResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordPreOpEvaluation(Guid surgeryId, [FromBody] CreatePreOpEvaluationRequest request, CancellationToken cancellationToken)
        {
            var validation = await _preOpValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _surgeryService.RecordPreOpEvaluationAsync(surgeryId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("{surgeryId:guid}/pre-op")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(PreOpEvaluationResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPreOpEvaluation(Guid surgeryId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetPreOpEvaluationAsync(surgeryId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/safety-checklist/sign-in")]
        [Authorize]
        [HasPermission(Permissions.Surgery.SafetyChecklist)]
        [ProducesResponseType(typeof(SurgicalSafetyChecklistResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExecuteSignInChecklist(Guid surgeryId, [FromBody] ExecuteSignInChecklistRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _surgeryService.ExecuteSignInChecklistAsync(surgeryId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/safety-checklist/time-out")]
        [Authorize]
        [HasPermission(Permissions.Surgery.SafetyChecklist)]
        [ProducesResponseType(typeof(SurgicalSafetyChecklistResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExecuteTimeOutChecklist(Guid surgeryId, [FromBody] ExecuteTimeOutChecklistRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _surgeryService.ExecuteTimeOutChecklistAsync(surgeryId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/safety-checklist/sign-out")]
        [Authorize]
        [HasPermission(Permissions.Surgery.SafetyChecklist)]
        [ProducesResponseType(typeof(SurgicalSafetyChecklistResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExecuteSignOutChecklist(Guid surgeryId, [FromBody] ExecuteSignOutChecklistRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _surgeryService.ExecuteSignOutChecklistAsync(surgeryId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("{surgeryId:guid}/safety-checklist")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(SurgicalSafetyChecklistResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSafetyChecklist(Guid surgeryId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetSafetyChecklistAsync(surgeryId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/intra-op")]
        [Authorize]
        [HasPermission(Permissions.Surgery.IntraOp)]
        [ProducesResponseType(typeof(IntraOpLogResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordIntraOpLog(Guid surgeryId, [FromBody] CreateIntraOpLogRequest request, CancellationToken cancellationToken)
        {
            var validation = await _intraOpValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _surgeryService.RecordIntraOpLogAsync(surgeryId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("{surgeryId:guid}/intra-op")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(IntraOpLogResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetIntraOpLog(Guid surgeryId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetIntraOpLogAsync(surgeryId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/pacu")]
        [Authorize]
        [HasPermission(Permissions.Surgery.PACU)]
        [ProducesResponseType(typeof(PacuRecordResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordPacu(Guid surgeryId, [FromBody] CreatePacuRecordRequest request, CancellationToken cancellationToken)
        {
            var validation = await _pacuValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _surgeryService.RecordPacuRecoveryAsync(surgeryId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("{surgeryId:guid}/pacu")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(PacuRecordResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPacu(Guid surgeryId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetPacuRecordAsync(surgeryId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/operative-report")]
        [Authorize]
        [HasPermission(Permissions.Surgery.OperativeReport)]
        [ProducesResponseType(typeof(OperativeReportResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordOperativeReport(Guid surgeryId, [FromBody] CreateOperativeReportRequest request, CancellationToken cancellationToken)
        {
            var validation = await _operativeReportValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _surgeryService.RecordOperativeReportAsync(surgeryId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("{surgeryId:guid}/operative-report")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(OperativeReportResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOperativeReport(Guid surgeryId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetOperativeReportAsync(surgeryId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{surgeryId:guid}/consumables")]
        [Authorize]
        [HasPermission(Permissions.Surgery.Consumables)]
        [ProducesResponseType(typeof(SurgicalConsumableResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddConsumable(Guid surgeryId, [FromBody] AddSurgicalConsumableRequest request, CancellationToken cancellationToken)
        {
            var validation = await _consumableValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _surgeryService.AddSurgicalConsumableAsync(surgeryId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("{surgeryId:guid}/consumables")]
        [Authorize]
        [HasPermission(Permissions.Surgery.View)]
        [ProducesResponseType(typeof(IReadOnlyList<SurgicalConsumableResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetConsumables(Guid surgeryId, CancellationToken cancellationToken)
        {
            var result = await _surgeryService.GetSurgicalConsumablesAsync(surgeryId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
