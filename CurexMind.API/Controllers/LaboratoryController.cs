using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Laboratory;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/lab")]
    [ApiController]
    public class LaboratoryController : ControllerBase
    {
        private readonly ILaboratoryService _labService;
        private readonly IValidator<CollectSpecimenRequest> _collectValidator;
        private readonly IValidator<RejectSpecimenRequest> _rejectValidator;
        private readonly IValidator<BatchEnterLabResultsRequest> _batchResultsValidator;
        private readonly IValidator<AcknowledgePanicAlertRequest> _panicValidator;

        public LaboratoryController(
            ILaboratoryService labService,
            IValidator<CollectSpecimenRequest> collectValidator,
            IValidator<RejectSpecimenRequest> rejectValidator,
            IValidator<BatchEnterLabResultsRequest> batchResultsValidator,
            IValidator<AcknowledgePanicAlertRequest> panicValidator)
        {
            _labService = labService;
            _collectValidator = collectValidator;
            _rejectValidator = rejectValidator;
            _batchResultsValidator = batchResultsValidator;
            _panicValidator = panicValidator;
        }

        [HttpPost("specimens/collect")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.CollectSpecimen)]
        [ProducesResponseType(typeof(LabSpecimenResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CollectSpecimen([FromBody] CollectSpecimenRequest request, CancellationToken cancellationToken)
        {
            var validation = await _collectValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _labService.CollectSpecimenAsync(userId, request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetSpecimenById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpPost("specimens/{id:guid}/receive")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.ReceiveSpecimen)]
        [ProducesResponseType(typeof(LabSpecimenResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ReceiveSpecimen(Guid id, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _labService.ReceiveSpecimenInLabAsync(id, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("specimens/{id:guid}/reject")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.ReceiveSpecimen)]
        [ProducesResponseType(typeof(LabSpecimenResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RejectSpecimen(Guid id, [FromBody] RejectSpecimenRequest request, CancellationToken cancellationToken)
        {
            var validation = await _rejectValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _labService.RejectSpecimenAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("specimens/worklist")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<LabSpecimenResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWorklist([FromQuery] LabWorklistFilterRequest filter, CancellationToken cancellationToken)
        {
            var result = await _labService.GetWorklistAsync(filter, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("specimens/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.View)]
        [ProducesResponseType(typeof(LabSpecimenResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSpecimenById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _labService.GetSpecimenByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("specimens/{id:guid}/results")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.EnterResults)]
        [ProducesResponseType(typeof(IReadOnlyList<LabTestParameterResultResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EnterResults(Guid id, [FromBody] BatchEnterLabResultsRequest request, CancellationToken cancellationToken)
        {
            var validation = await _batchResultsValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _labService.EnterResultsAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("specimens/{id:guid}/results")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<LabTestParameterResultResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSpecimenResults(Guid id, CancellationToken cancellationToken)
        {
            var result = await _labService.GetSpecimenResultsAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("specimens/{id:guid}/verify")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.Verify)]
        [ProducesResponseType(typeof(LabVerificationResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> VerifyReport(Guid id, [FromBody] VerifyLabReportRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _labService.VerifyReportAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("specimens/{id:guid}/acknowledge-panic")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.AcknowledgePanic)]
        [ProducesResponseType(typeof(LabVerificationResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> AcknowledgePanicAlert(Guid id, [FromBody] AcknowledgePanicAlertRequest request, CancellationToken cancellationToken)
        {
            var validation = await _panicValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _labService.AcknowledgePanicAlertAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("specimens/{id:guid}/report")]
        [Authorize]
        [HasPermission(Permissions.Laboratory.PrintReport)]
        [ProducesResponseType(typeof(LabReportPrintResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateReport(Guid id, CancellationToken cancellationToken)
        {
            var result = await _labService.GeneratePrintableReportAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
