using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Inpatient;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/inpatient")]
    [ApiController]
    public class InpatientController : ControllerBase
    {
        private readonly IInpatientService _inpatientService;
        private readonly IValidator<AdmitPatientRequest> _admitValidator;
        private readonly IValidator<CreateInpatientRoundNoteRequest> _roundNoteValidator;
        private readonly IValidator<ScheduleMarItemRequest> _marValidator;
        private readonly IValidator<TransferBedRequest> _transferValidator;
        private readonly IValidator<DischargePatientRequest> _dischargeValidator;

        public InpatientController(
            IInpatientService inpatientService,
            IValidator<AdmitPatientRequest> admitValidator,
            IValidator<CreateInpatientRoundNoteRequest> roundNoteValidator,
            IValidator<ScheduleMarItemRequest> marValidator,
            IValidator<TransferBedRequest> transferValidator,
            IValidator<DischargePatientRequest> dischargeValidator)
        {
            _inpatientService = inpatientService;
            _admitValidator = admitValidator;
            _roundNoteValidator = roundNoteValidator;
            _marValidator = marValidator;
            _transferValidator = transferValidator;
            _dischargeValidator = dischargeValidator;
        }

        [HttpPost("admissions")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.Admit)]
        [ProducesResponseType(typeof(InpatientStayResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AdmitPatient([FromBody] AdmitPatientRequest request, CancellationToken cancellationToken)
        {
            var validation = await _admitValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _inpatientService.AdmitPatientAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetStayById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet("stays/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.View)]
        [ProducesResponseType(typeof(InpatientStayResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStayById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _inpatientService.GetStayByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("wards/occupancy-map")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.View)]
        [ProducesResponseType(typeof(IReadOnlyList<WardBedMapResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWardBedOccupancyMap([FromQuery] Guid? clinicId, CancellationToken cancellationToken)
        {
            var result = await _inpatientService.GetWardBedOccupancyMapAsync(clinicId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("stays/{stayId:guid}/care-rounds")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.CareRounds)]
        [ProducesResponseType(typeof(InpatientRoundNoteResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordCareRound(Guid stayId, [FromBody] CreateInpatientRoundNoteRequest request, CancellationToken cancellationToken)
        {
            var validation = await _roundNoteValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inpatientService.RecordCareRoundNoteAsync(stayId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("stays/{stayId:guid}/care-rounds")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.View)]
        [ProducesResponseType(typeof(IReadOnlyList<InpatientRoundNoteResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCareRoundNotes(Guid stayId, CancellationToken cancellationToken)
        {
            var result = await _inpatientService.GetCareRoundNotesAsync(stayId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("stays/{stayId:guid}/mar")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.MAR)]
        [ProducesResponseType(typeof(InpatientMarItemResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ScheduleMarItem(Guid stayId, [FromBody] ScheduleMarItemRequest request, CancellationToken cancellationToken)
        {
            var validation = await _marValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _inpatientService.ScheduleMarItemAsync(stayId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPut("mar/{marItemId:guid}/administer")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.MAR)]
        [ProducesResponseType(typeof(InpatientMarItemResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> AdministerMarItem(Guid marItemId, [FromBody] AdministerMarItemRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inpatientService.AdministerMarItemAsync(marItemId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("stays/{stayId:guid}/mar")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.View)]
        [ProducesResponseType(typeof(IReadOnlyList<InpatientMarItemResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMarItems(Guid stayId, CancellationToken cancellationToken)
        {
            var result = await _inpatientService.GetMarItemsAsync(stayId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("stays/{stayId:guid}/transfer-bed")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.Transfer)]
        [ProducesResponseType(typeof(BedTransferResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TransferBed(Guid stayId, [FromBody] TransferBedRequest request, CancellationToken cancellationToken)
        {
            var validation = await _transferValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inpatientService.TransferBedAsync(stayId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("stays/{stayId:guid}/transfers")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.View)]
        [ProducesResponseType(typeof(IReadOnlyList<BedTransferResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBedTransferHistory(Guid stayId, CancellationToken cancellationToken)
        {
            var result = await _inpatientService.GetBedTransferHistoryAsync(stayId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("beds/{bedId:guid}/housekeeping")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.Housekeeping)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateBedHousekeeping(Guid bedId, [FromBody] UpdateBedHousekeepingRequest request, CancellationToken cancellationToken)
        {
            var result = await _inpatientService.UpdateBedHousekeepingStatusAsync(bedId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("stays/{stayId:guid}/discharge")]
        [Authorize]
        [HasPermission(Permissions.Inpatient.Discharge)]
        [ProducesResponseType(typeof(DischargeSummaryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DischargePatient(Guid stayId, [FromBody] DischargePatientRequest request, CancellationToken cancellationToken)
        {
            var validation = await _dischargeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inpatientService.DischargePatientAsync(stayId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
