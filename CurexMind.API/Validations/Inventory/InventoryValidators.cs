using CurexMind.API.Contracts.Inventory;
using FluentValidation;

namespace CurexMind.API.Validations.Inventory
{
    public class CreateWarehouseRequestValidator : AbstractValidator<CreateWarehouseRequest>
    {
        public CreateWarehouseRequestValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(50).WithMessage("Warehouse code is required.");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("Warehouse name is required.");
            RuleFor(x => x.LocationType).IsInEnum().WithMessage("Valid warehouse location type is required.");
        }
    }

    public class CreateInventoryItemRequestValidator : AbstractValidator<CreateInventoryItemRequest>
    {
        public CreateInventoryItemRequestValidator()
        {
            RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(50).WithMessage("Item code is required.");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("Item name is required.");
            RuleFor(x => x.Category).IsInEnum().WithMessage("Valid inventory category is required.");
            RuleFor(x => x.StandardCostEGP).GreaterThanOrEqualTo(0).WithMessage("Standard cost must be non-negative.");
            RuleFor(x => x.ReorderLevelQuantity).GreaterThanOrEqualTo(0).WithMessage("Reorder level quantity must be non-negative.");
        }
    }

    public class ReceiveStockBatchRequestValidator : AbstractValidator<ReceiveStockBatchRequest>
    {
        public ReceiveStockBatchRequestValidator()
        {
            RuleFor(x => x.WarehouseId).NotEmpty().WithMessage("Warehouse ID is required.");
            RuleFor(x => x.InventoryItemId).NotEmpty().WithMessage("Inventory item ID is required.");
            RuleFor(x => x.BatchNumber).NotEmpty().MaximumLength(100).WithMessage("Batch number is required.");
            RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Received quantity must be greater than 0.");
            RuleFor(x => x.UnitPriceEGP).GreaterThanOrEqualTo(0).WithMessage("Unit price must be non-negative.");
            RuleFor(x => x.ExpiryDate).GreaterThan(DateTime.UtcNow).WithMessage("Batch expiry date must be in the future.");
        }
    }

    public class CreatePurchaseOrderRequestValidator : AbstractValidator<CreatePurchaseOrderRequest>
    {
        public CreatePurchaseOrderRequestValidator()
        {
            RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200).WithMessage("Supplier name is required.");
            RuleFor(x => x.Items).NotEmpty().WithMessage("At least one purchase order item is required.");
            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.InventoryItemId).NotEmpty().WithMessage("Item ID is required.");
                item.RuleFor(i => i.QuantityOrdered).GreaterThan(0).WithMessage("Quantity ordered must be greater than 0.");
                item.RuleFor(i => i.UnitCostEGP).GreaterThanOrEqualTo(0).WithMessage("Unit cost must be non-negative.");
            });
        }
    }

    public class CreateCssdCycleRequestValidator : AbstractValidator<CreateCssdCycleRequest>
    {
        public CreateCssdCycleRequestValidator()
        {
            RuleFor(x => x.AutoclaveMachineId).NotEmpty().MaximumLength(50).WithMessage("Autoclave machine ID is required.");
            RuleFor(x => x.SterilizationTemperatureC).GreaterThan(100).WithMessage("Sterilization temperature must exceed 100°C.");
            RuleFor(x => x.SterilizationPressurePsi).GreaterThan(0).WithMessage("Sterilization pressure must be greater than 0 PSI.");
            RuleFor(x => x.SterilePacksCount).GreaterThan(0).WithMessage("Sterile pack count must be greater than 0.");
        }
    }

    public class CreateBiomedicalAssetRequestValidator : AbstractValidator<CreateBiomedicalAssetRequest>
    {
        public CreateBiomedicalAssetRequestValidator()
        {
            RuleFor(x => x.AssetTag).NotEmpty().MaximumLength(50).WithMessage("Asset tag is required.");
            RuleFor(x => x.EquipmentName).NotEmpty().MaximumLength(200).WithMessage("Equipment name is required.");
            RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(100).WithMessage("Serial number is required.");
            RuleFor(x => x.DepartmentLocation).NotEmpty().MaximumLength(100).WithMessage("Department location is required.");
        }
    }
}
