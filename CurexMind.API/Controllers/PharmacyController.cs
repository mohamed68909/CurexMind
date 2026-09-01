using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Pharmacy;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/pharmacy")]
    [ApiController]
    public class PharmacyController : ControllerBase
    {
        private readonly IPharmacyService _pharmacyService;
        private readonly IValidator<CreateMedicationCatalogItemRequest> _medValidator;
        private readonly IValidator<ReplenishInventoryBatchRequest> _batchValidator;
        private readonly IValidator<DispensePrescriptionRequest> _dispenseValidator;

        public PharmacyController(
            IPharmacyService pharmacyService,
            IValidator<CreateMedicationCatalogItemRequest> medValidator,
            IValidator<ReplenishInventoryBatchRequest> batchValidator,
            IValidator<DispensePrescriptionRequest> dispenseValidator)
        {
            _pharmacyService = pharmacyService;
            _medValidator = medValidator;
            _batchValidator = batchValidator;
            _dispenseValidator = dispenseValidator;
        }

        [HttpPost("medications")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.ManageCatalog)]
        [ProducesResponseType(typeof(MedicationCatalogItemResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateMedication([FromBody] CreateMedicationCatalogItemRequest request, CancellationToken cancellationToken)
        {
            var validation = await _medValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _pharmacyService.CreateMedicationAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetMedicationById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet("medications")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.View)]
        [ProducesResponseType(typeof(IReadOnlyList<MedicationCatalogItemResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedications([FromQuery] string? searchTerm, [FromQuery] bool lowStockOnly, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.GetMedicationsAsync(searchTerm, lowStockOnly, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("medications/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.View)]
        [ProducesResponseType(typeof(MedicationCatalogItemResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicationById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.GetMedicationByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("batches/replenish")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.ManageInventory)]
        [ProducesResponseType(typeof(MedicationInventoryBatchResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ReplenishBatch([FromBody] ReplenishInventoryBatchRequest request, CancellationToken cancellationToken)
        {
            var validation = await _batchValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _pharmacyService.ReplenishBatchAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("medications/{id:guid}/batches")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.View)]
        [ProducesResponseType(typeof(IReadOnlyList<MedicationInventoryBatchResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedicationBatches(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.GetMedicationBatchesAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("prescriptions/{id:guid}/check-interactions")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.VerifyPrescription)]
        [ProducesResponseType(typeof(InteractionCheckResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckInteractions(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.CheckInteractionsAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("prescriptions/{id:guid}/dispense")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.Dispense)]
        [ProducesResponseType(typeof(PrescriptionDispenseOrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DispensePrescription(Guid id, [FromBody] DispensePrescriptionRequest request, CancellationToken cancellationToken)
        {
            var validation = await _dispenseValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _pharmacyService.DispensePrescriptionAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("dispense-orders/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.View)]
        [ProducesResponseType(typeof(PrescriptionDispenseOrderResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDispenseOrder(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.GetDispenseOrderByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("controlled-substances/logs")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.ControlledSubstances)]
        [ProducesResponseType(typeof(IReadOnlyList<ControlledSubstanceLogResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetControlledSubstanceLogs([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.GetControlledSubstanceLogsAsync(fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("dispense-orders/{id:guid}/labels")]
        [Authorize]
        [HasPermission(Permissions.Pharmacy.PrintLabels)]
        [ProducesResponseType(typeof(IReadOnlyList<PharmacyDispensingLabelDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDispensingLabels(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pharmacyService.GenerateDispensingLabelsAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
