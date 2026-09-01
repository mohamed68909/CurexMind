using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Billing;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/billing")]
    [ApiController]
    public class BillingController : ControllerBase
    {
        private readonly IBillingAndRcmService _billingService;
        private readonly IValidator<CreateInsuranceCompanyRequest> _companyValidator;
        private readonly IValidator<CreateInsurancePlanRequest> _planValidator;
        private readonly IValidator<EnrollPatientPolicyRequest> _policyValidator;
        private readonly IValidator<CreateBillingChargeRequest> _chargeValidator;
        private readonly IValidator<GenerateMedicalClaimRequest> _claimValidator;
        private readonly IValidator<CollectInvoicePaymentRequest> _paymentValidator;
        private readonly IValidator<AppealClaimRequest> _appealValidator;

        public BillingController(
            IBillingAndRcmService billingService,
            IValidator<CreateInsuranceCompanyRequest> companyValidator,
            IValidator<CreateInsurancePlanRequest> planValidator,
            IValidator<EnrollPatientPolicyRequest> policyValidator,
            IValidator<CreateBillingChargeRequest> chargeValidator,
            IValidator<GenerateMedicalClaimRequest> claimValidator,
            IValidator<CollectInvoicePaymentRequest> paymentValidator,
            IValidator<AppealClaimRequest> appealValidator)
        {
            _billingService = billingService;
            _companyValidator = companyValidator;
            _planValidator = planValidator;
            _policyValidator = policyValidator;
            _chargeValidator = chargeValidator;
            _claimValidator = claimValidator;
            _paymentValidator = paymentValidator;
            _appealValidator = appealValidator;
        }

        [HttpPost("insurance/companies")]
        [Authorize]
        [HasPermission(Permissions.Billing.ManageInsurance)]
        [ProducesResponseType(typeof(InsuranceCompanyResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateInsuranceCompany([FromBody] CreateInsuranceCompanyRequest request, CancellationToken cancellationToken)
        {
            var validation = await _companyValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _billingService.CreateInsuranceCompanyAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("insurance/companies")]
        [Authorize]
        [HasPermission(Permissions.Billing.View)]
        [ProducesResponseType(typeof(IReadOnlyList<InsuranceCompanyResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInsuranceCompanies(CancellationToken cancellationToken)
        {
            var result = await _billingService.GetInsuranceCompaniesAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("insurance/plans")]
        [Authorize]
        [HasPermission(Permissions.Billing.ManageInsurance)]
        [ProducesResponseType(typeof(InsurancePlanResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateInsurancePlan([FromBody] CreateInsurancePlanRequest request, CancellationToken cancellationToken)
        {
            var validation = await _planValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _billingService.CreateInsurancePlanAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/policies")]
        [Authorize]
        [HasPermission(Permissions.Billing.ManageInsurance)]
        [ProducesResponseType(typeof(PatientInsurancePolicyResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EnrollPatientPolicy(Guid patientId, [FromBody] EnrollPatientPolicyRequest request, CancellationToken cancellationToken)
        {
            var validation = await _policyValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _billingService.EnrollPatientPolicyAsync(patientId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/policies")]
        [Authorize]
        [HasPermission(Permissions.Billing.View)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientInsurancePolicyResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientPolicies(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _billingService.GetPatientPoliciesAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("charges")]
        [Authorize]
        [HasPermission(Permissions.Billing.CaptureCharges)]
        [ProducesResponseType(typeof(BillingChargeResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CaptureCharge([FromBody] CreateBillingChargeRequest request, CancellationToken cancellationToken)
        {
            var validation = await _chargeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _billingService.CaptureChargeAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/unbilled-charges")]
        [Authorize]
        [HasPermission(Permissions.Billing.View)]
        [ProducesResponseType(typeof(IReadOnlyList<BillingChargeResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUnbilledCharges(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _billingService.GetUnbilledChargesForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("claims/generate")]
        [Authorize]
        [HasPermission(Permissions.Billing.GenerateClaims)]
        [ProducesResponseType(typeof(MedicalClaimResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GenerateClaim([FromBody] GenerateMedicalClaimRequest request, CancellationToken cancellationToken)
        {
            var validation = await _claimValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _billingService.GenerateClaimAsync(request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetClaimById), new { id = result.Value.Id }, result.Value) : result.ToProblem();
        }

        [HttpGet("claims/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Billing.View)]
        [ProducesResponseType(typeof(MedicalClaimResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetClaimById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _billingService.GetClaimByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("claims/{id:guid}/adjudicate")]
        [Authorize]
        [HasPermission(Permissions.Billing.AdjudicateClaims)]
        [ProducesResponseType(typeof(MedicalClaimResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> AdjudicateClaim(Guid id, [FromBody] AdjudicateClaimRequest request, CancellationToken cancellationToken)
        {
            var result = await _billingService.AdjudicateClaimAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("claims/{id:guid}/appeal")]
        [Authorize]
        [HasPermission(Permissions.Billing.GenerateClaims)]
        [ProducesResponseType(typeof(MedicalClaimResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AppealClaim(Guid id, [FromBody] AppealClaimRequest request, CancellationToken cancellationToken)
        {
            var validation = await _appealValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _billingService.AppealClaimAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("invoices/{id:guid}/payments")]
        [Authorize]
        [HasPermission(Permissions.Billing.ProcessPayments)]
        [ProducesResponseType(typeof(PatientReceiptResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CollectPayment(Guid id, [FromBody] CollectInvoicePaymentRequest request, CancellationToken cancellationToken)
        {
            var validation = await _paymentValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _billingService.CollectInvoicePaymentAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("invoices/{id:guid}/tax-invoice/print")]
        [Authorize]
        [HasPermission(Permissions.Billing.PrintTaxInvoice)]
        [ProducesResponseType(typeof(TaxInvoicePrintResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> PrintTaxInvoice(Guid id, CancellationToken cancellationToken)
        {
            var result = await _billingService.GenerateTaxInvoicePrintAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
