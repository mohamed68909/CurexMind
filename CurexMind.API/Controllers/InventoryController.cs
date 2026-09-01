using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/inventory")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryAndCssdService _inventoryService;
        private readonly IValidator<CreateWarehouseRequest> _warehouseValidator;
        private readonly IValidator<CreateInventoryItemRequest> _itemValidator;
        private readonly IValidator<ReceiveStockBatchRequest> _batchValidator;
        private readonly IValidator<CreatePurchaseOrderRequest> _poValidator;
        private readonly IValidator<CreateCssdCycleRequest> _cssdValidator;
        private readonly IValidator<CreateBiomedicalAssetRequest> _assetValidator;

        public InventoryController(
            IInventoryAndCssdService inventoryService,
            IValidator<CreateWarehouseRequest> warehouseValidator,
            IValidator<CreateInventoryItemRequest> itemValidator,
            IValidator<ReceiveStockBatchRequest> batchValidator,
            IValidator<CreatePurchaseOrderRequest> poValidator,
            IValidator<CreateCssdCycleRequest> cssdValidator,
            IValidator<CreateBiomedicalAssetRequest> assetValidator)
        {
            _inventoryService = inventoryService;
            _warehouseValidator = warehouseValidator;
            _itemValidator = itemValidator;
            _batchValidator = batchValidator;
            _poValidator = poValidator;
            _cssdValidator = cssdValidator;
            _assetValidator = assetValidator;
        }

        #region Warehouses & Items

        [HttpPost("warehouses")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ManageWarehouses)]
        [ProducesResponseType(typeof(WarehouseResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateWarehouse([FromBody] CreateWarehouseRequest request, CancellationToken cancellationToken)
        {
            var validation = await _warehouseValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _inventoryService.CreateWarehouseAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("warehouses")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<WarehouseResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWarehouses(CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetWarehousesAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("items")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ManageItems)]
        [ProducesResponseType(typeof(InventoryItemResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateItem([FromBody] CreateInventoryItemRequest request, CancellationToken cancellationToken)
        {
            var validation = await _itemValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _inventoryService.CreateInventoryItemAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("items")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<InventoryItemResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetItems(CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetInventoryItemsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("items/low-stock-alerts")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<InventoryItemResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLowStockAlerts(CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetLowStockAlertsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("batches/receive")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ReceiveStock)]
        [ProducesResponseType(typeof(StockBatchResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ReceiveStockBatch([FromBody] ReceiveStockBatchRequest request, CancellationToken cancellationToken)
        {
            var validation = await _batchValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inventoryService.ReceiveStockBatchAsync(request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("warehouses/{warehouseId:guid}/batches")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<StockBatchResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBatches(Guid warehouseId, CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetBatchesForWarehouseAsync(warehouseId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Purchase Orders

        [HttpPost("purchase-orders")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ManagePurchaseOrders)]
        [ProducesResponseType(typeof(PurchaseOrderResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request, CancellationToken cancellationToken)
        {
            var validation = await _poValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _inventoryService.CreatePurchaseOrderAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("purchase-orders/{id:guid}/approve")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ApprovePurchaseOrders)]
        [ProducesResponseType(typeof(PurchaseOrderResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ApprovePurchaseOrder(Guid id, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inventoryService.ApprovePurchaseOrderAsync(id, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("purchase-orders/{id:guid}/receive")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ReceiveStock)]
        [ProducesResponseType(typeof(PurchaseOrderResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ReceivePurchaseOrder(Guid id, [FromBody] ReceivePurchaseOrderRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inventoryService.ReceivePurchaseOrderAsync(id, request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("purchase-orders/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(PurchaseOrderResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPurchaseOrder(Guid id, CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetPurchaseOrderByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region CSSD

        [HttpPost("cssd/cycles")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ManageCssd)]
        [ProducesResponseType(typeof(CssdCycleResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> RecordCssdCycle([FromBody] CreateCssdCycleRequest request, CancellationToken cancellationToken)
        {
            var validation = await _cssdValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inventoryService.RecordCssdCycleAsync(request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("cssd/cycles")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<CssdCycleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCssdCycles(CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetCssdCyclesAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Biomedical Assets

        [HttpPost("biomedical/assets")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ManageBiomedical)]
        [ProducesResponseType(typeof(BiomedicalAssetResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateBiomedicalAsset([FromBody] CreateBiomedicalAssetRequest request, CancellationToken cancellationToken)
        {
            var validation = await _assetValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _inventoryService.CreateBiomedicalAssetAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("biomedical/assets")]
        [Authorize]
        [HasPermission(Permissions.Inventory.View)]
        [ProducesResponseType(typeof(IReadOnlyList<BiomedicalAssetResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBiomedicalAssets(CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetBiomedicalAssetsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("biomedical/assets/{id:guid}/maintenance-logs")]
        [Authorize]
        [HasPermission(Permissions.Inventory.ManageBiomedical)]
        [ProducesResponseType(typeof(BiomedicalMaintenanceLogResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddMaintenanceLog(Guid id, [FromBody] CreateBiomedicalMaintenanceLogRequest request, CancellationToken cancellationToken)
        {
            var result = await _inventoryService.AddMaintenanceLogAsync(id, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        #endregion

        #region Department Consumption & Billing

        [HttpPost("consumption/log-and-bill")]
        [Authorize]
        [HasPermission(Permissions.Inventory.LogConsumption)]
        [ProducesResponseType(typeof(ConsumptionResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> LogConsumptionAndBill([FromBody] LogConsumptionAndBillRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _inventoryService.LogConsumptionAndBillAsync(request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
