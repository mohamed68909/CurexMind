using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/receptionist")]
    [ApiController]
    public class ReceptionistController : ControllerBase
    {
        private readonly IReceptionistWorkflowService _receptionService;
        private readonly IValidator<QuickWalkInPatientRequest> _walkInValidator;
        private readonly IValidator<CollectFrontDeskFeeRequest> _paymentValidator;
        private readonly IValidator<OpenCashDrawerShiftRequest> _openShiftValidator;
        private readonly IValidator<CloseCashDrawerShiftRequest> _closeShiftValidator;

        public ReceptionistController(
            IReceptionistWorkflowService receptionService,
            IValidator<QuickWalkInPatientRequest> walkInValidator,
            IValidator<CollectFrontDeskFeeRequest> paymentValidator,
            IValidator<OpenCashDrawerShiftRequest> openShiftValidator,
            IValidator<CloseCashDrawerShiftRequest> closeShiftValidator)
        {
            _receptionService = receptionService;
            _walkInValidator = walkInValidator;
            _paymentValidator = paymentValidator;
            _openShiftValidator = openShiftValidator;
            _closeShiftValidator = closeShiftValidator;
        }

        [HttpGet("patients/fast-search")]
        [Authorize]
        [HasPermission(Permissions.Reception.View)]
        [ProducesResponseType(typeof(IReadOnlyList<FastPatientSearchResult>), StatusCodes.Status200OK)]
        public async Task<IActionResult> FastSearch([FromQuery] string query, CancellationToken cancellationToken)
        {
            var result = await _receptionService.FastSearchPatientsAsync(query, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/quick-register")]
        [Authorize]
        [HasPermission(Permissions.Reception.RegisterWalkIn)]
        [ProducesResponseType(typeof(QuickWalkInResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> QuickRegisterWalkIn([FromBody] QuickWalkInPatientRequest request, CancellationToken cancellationToken)
        {
            var validation = await _walkInValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _receptionService.QuickRegisterWalkInPatientAsync(userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("appointments/{id:guid}/check-in")]
        [Authorize]
        [HasPermission(Permissions.Reception.CheckIn)]
        [ProducesResponseType(typeof(QueueTokenResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CheckInAppointment(Guid id, [FromBody] CheckInAppointmentRequest request, CancellationToken cancellationToken)
        {
            var result = await _receptionService.CheckInAppointmentAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("doctors/availability-dashboard")]
        [Authorize]
        [HasPermission(Permissions.Reception.Dashboard)]
        [ProducesResponseType(typeof(IReadOnlyList<ClinicAvailabilityOverview>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorAvailabilityDashboard(CancellationToken cancellationToken)
        {
            var result = await _receptionService.GetDoctorAvailabilityDashboardAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("payments/collect-fee")]
        [Authorize]
        [HasPermission(Permissions.Reception.CollectPayment)]
        [ProducesResponseType(typeof(FrontDeskReceiptResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CollectFee([FromBody] CollectFrontDeskFeeRequest request, CancellationToken cancellationToken)
        {
            var validation = await _paymentValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _receptionService.CollectFrontDeskFeeAsync(userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("appointments/{id:guid}/no-show")]
        [Authorize]
        [HasPermission(Permissions.Reception.CheckIn)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkNoShow(Guid id, [FromQuery] string? reason, CancellationToken cancellationToken)
        {
            var result = await _receptionService.MarkAppointmentNoShowAsync(id, reason, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPost("shifts/open")]
        [Authorize]
        [HasPermission(Permissions.Reception.ManageShifts)]
        [ProducesResponseType(typeof(CashDrawerShiftResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> OpenShift([FromBody] OpenCashDrawerShiftRequest request, CancellationToken cancellationToken)
        {
            var validation = await _openShiftValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _receptionService.OpenShiftAsync(userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("shifts/close")]
        [Authorize]
        [HasPermission(Permissions.Reception.ManageShifts)]
        [ProducesResponseType(typeof(CashDrawerShiftResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CloseShift([FromBody] CloseCashDrawerShiftRequest request, CancellationToken cancellationToken)
        {
            var validation = await _closeShiftValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _receptionService.CloseShiftAsync(userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("shifts/current")]
        [Authorize]
        [HasPermission(Permissions.Reception.ManageShifts)]
        [ProducesResponseType(typeof(CashDrawerShiftResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCurrentShift(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _receptionService.GetCurrentShiftAsync(userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
