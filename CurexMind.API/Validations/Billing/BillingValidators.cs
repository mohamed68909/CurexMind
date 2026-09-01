using CurexMind.API.Contracts.Billing;
using FluentValidation;

namespace CurexMind.API.Validations.Billing
{
    public class CreateInsuranceCompanyRequestValidator : AbstractValidator<CreateInsuranceCompanyRequest>
    {
        public CreateInsuranceCompanyRequestValidator()
        {
            RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200).WithMessage("Company name is required.");
            RuleFor(x => x.PayerCode).NotEmpty().MaximumLength(50).WithMessage("Payer code is required.");
            RuleFor(x => x.ContactEmail).NotEmpty().EmailAddress().WithMessage("Valid contact email is required.");
            RuleFor(x => x.ContactPhone).NotEmpty().WithMessage("Contact phone is required.");
        }
    }

    public class CreateInsurancePlanRequestValidator : AbstractValidator<CreateInsurancePlanRequest>
    {
        public CreateInsurancePlanRequestValidator()
        {
            RuleFor(x => x.PlanName).NotEmpty().MaximumLength(200).WithMessage("Plan name is required.");
            RuleFor(x => x.CoveragePercentage).InclusiveBetween(0, 100).WithMessage("Coverage percentage must be between 0% and 100%.");
            RuleFor(x => x.FixedCoPayEGP).GreaterThanOrEqualTo(0).WithMessage("Fixed co-pay must be 0 or greater.");
        }
    }

    public class EnrollPatientPolicyRequestValidator : AbstractValidator<EnrollPatientPolicyRequest>
    {
        public EnrollPatientPolicyRequestValidator()
        {
            RuleFor(x => x.PolicyNumber).NotEmpty().MaximumLength(100).WithMessage("Policy number is required.");
            RuleFor(x => x.MemberId).NotEmpty().MaximumLength(100).WithMessage("Member ID is required.");
            RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate).WithMessage("End date must be after start date.");
        }
    }

    public class CreateBillingChargeRequestValidator : AbstractValidator<CreateBillingChargeRequest>
    {
        public CreateBillingChargeRequestValidator()
        {
            RuleFor(x => x.ServiceCode).NotEmpty().MaximumLength(50).WithMessage("Service code is required.");
            RuleFor(x => x.Description).NotEmpty().MaximumLength(300).WithMessage("Description is required.");
            RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than 0.");
            RuleFor(x => x.UnitPriceEGP).GreaterThanOrEqualTo(0).WithMessage("Unit price must be 0 or greater.");
        }
    }

    public class GenerateMedicalClaimRequestValidator : AbstractValidator<GenerateMedicalClaimRequest>
    {
        public GenerateMedicalClaimRequestValidator()
        {
            RuleFor(x => x.PrimaryIcd10Code).NotEmpty().MaximumLength(50).WithMessage("Primary ICD-10 diagnosis code is required.");
            RuleFor(x => x.PrimaryDiagnosis).NotEmpty().MaximumLength(300).WithMessage("Primary diagnosis description is required.");
            RuleFor(x => x.Items).NotEmpty().WithMessage("Claim must contain at least one billable item.");
        }
    }

    public class CollectInvoicePaymentRequestValidator : AbstractValidator<CollectInvoicePaymentRequest>
    {
        public CollectInvoicePaymentRequestValidator()
        {
            RuleFor(x => x.AmountPaidEGP).GreaterThan(0).WithMessage("Payment amount must be greater than 0.");
            RuleFor(x => x.PaymentMethod).IsInEnum().WithMessage("Valid payment method tender is required.");
        }
    }

    public class AppealClaimRequestValidator : AbstractValidator<AppealClaimRequest>
    {
        public AppealClaimRequestValidator()
        {
            RuleFor(x => x.AppealNotes).NotEmpty().MaximumLength(2000).WithMessage("Appeal justification notes are required.");
        }
    }
}
