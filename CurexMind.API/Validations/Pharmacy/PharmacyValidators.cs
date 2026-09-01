using CurexMind.API.Contracts.Pharmacy;
using FluentValidation;

namespace CurexMind.API.Validations.Pharmacy
{
    public class CreateMedicationCatalogItemRequestValidator : AbstractValidator<CreateMedicationCatalogItemRequest>
    {
        public CreateMedicationCatalogItemRequestValidator()
        {
            RuleFor(x => x.TradeName).NotEmpty().MaximumLength(200).WithMessage("Trade name is required.");
            RuleFor(x => x.GenericName).NotEmpty().MaximumLength(200).WithMessage("Generic chemical name is required.");
            RuleFor(x => x.DosageForm).IsInEnum().WithMessage("Valid dosage form is required.");
            RuleFor(x => x.Strength).NotEmpty().MaximumLength(100).WithMessage("Medication strength is required.");
            RuleFor(x => x.Route).NotEmpty().MaximumLength(100).WithMessage("Administration route is required.");
            RuleFor(x => x.ScheduleClass).IsInEnum().WithMessage("Valid medication schedule class is required.");
            RuleFor(x => x.UnitPriceEGP).GreaterThanOrEqualTo(0).WithMessage("Unit price must be 0 or greater.");
            RuleFor(x => x.ReorderThreshold).GreaterThanOrEqualTo(0).WithMessage("Reorder threshold must be 0 or greater.");
        }
    }

    public class ReplenishInventoryBatchRequestValidator : AbstractValidator<ReplenishInventoryBatchRequest>
    {
        public ReplenishInventoryBatchRequestValidator()
        {
            RuleFor(x => x.MedicationCatalogItemId).NotEmpty().WithMessage("Medication Catalog Item ID is required.");
            RuleFor(x => x.BatchNumber).NotEmpty().MaximumLength(100).WithMessage("Batch/Lot number is required.");
            RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be at least 1.");
            RuleFor(x => x.ExpiryDate).GreaterThan(DateTime.UtcNow).WithMessage("Batch expiry date must be in the future.");
            RuleFor(x => x.UnitCostEGP).GreaterThanOrEqualTo(0).WithMessage("Unit cost must be 0 or greater.");
        }
    }

    public class DispensePrescriptionRequestValidator : AbstractValidator<DispensePrescriptionRequest>
    {
        public DispensePrescriptionRequestValidator()
        {
            RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item must be specified for dispensing.");
            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.MedicationCatalogItemId).NotEmpty().WithMessage("Medication ID is required.");
                item.RuleFor(i => i.QuantityToDispense).GreaterThan(0).WithMessage("Dispense quantity must be greater than 0.");
            });
        }
    }
}
