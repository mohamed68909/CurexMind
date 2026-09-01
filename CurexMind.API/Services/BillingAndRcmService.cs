using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Billing;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text;

namespace CurexMind.API.Services
{
    public class BillingAndRcmService : IBillingAndRcmService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BillingAndRcmService> _logger;

        public BillingAndRcmService(
            ApplicationDbContext context,
            ILogger<BillingAndRcmService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Insurance Companies & Plans

        public async Task<Result<InsuranceCompanyResponse>> CreateInsuranceCompanyAsync(CreateInsuranceCompanyRequest request, CancellationToken cancellationToken = default)
        {
            var company = new InsuranceCompany
            {
                Id = Guid.CreateVersion7(),
                CompanyName = request.CompanyName.Trim(),
                PayerCode = request.PayerCode.Trim(),
                ContactEmail = request.ContactEmail.Trim(),
                ContactPhone = request.ContactPhone.Trim(),
                TaxNumber = request.TaxNumber?.Trim(),
                IsActive = true
            };

            await _context.InsuranceCompanies.AddAsync(company, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new InsuranceCompanyResponse(
                Id: company.Id,
                CompanyName: company.CompanyName,
                PayerCode: company.PayerCode,
                ContactEmail: company.ContactEmail,
                ContactPhone: company.ContactPhone,
                TaxNumber: company.TaxNumber,
                IsActive: company.IsActive,
                Plans: new List<InsurancePlanResponse>()
            ));
        }

        public async Task<Result<IReadOnlyList<InsuranceCompanyResponse>>> GetInsuranceCompaniesAsync(CancellationToken cancellationToken = default)
        {
            var companies = await _context.InsuranceCompanies
                .Include(c => c.Plans)
                .OrderBy(c => c.CompanyName)
                .ToListAsync(cancellationToken);

            var result = companies.Select(c => new InsuranceCompanyResponse(
                Id: c.Id,
                CompanyName: c.CompanyName,
                PayerCode: c.PayerCode,
                ContactEmail: c.ContactEmail,
                ContactPhone: c.ContactPhone,
                TaxNumber: c.TaxNumber,
                IsActive: c.IsActive,
                Plans: c.Plans.Select(p => new InsurancePlanResponse(
                    Id: p.Id,
                    InsuranceCompanyId: p.InsuranceCompanyId,
                    PlanName: p.PlanName,
                    NetworkTier: p.NetworkTier,
                    CoveragePercentage: p.CoveragePercentage,
                    FixedCoPayEGP: p.FixedCoPayEGP,
                    AnnualDeductibleEGP: p.AnnualDeductibleEGP,
                    MaxAnnualBenefitEGP: p.MaxAnnualBenefitEGP,
                    RequiresPriorAuthForSurgery: p.RequiresPriorAuthForSurgery,
                    RequiresPriorAuthForRadiology: p.RequiresPriorAuthForRadiology,
                    IsActive: p.IsActive
                )).ToList()
            )).ToList();

            return Result.Success<IReadOnlyList<InsuranceCompanyResponse>>(result);
        }

        public async Task<Result<InsurancePlanResponse>> CreateInsurancePlanAsync(CreateInsurancePlanRequest request, CancellationToken cancellationToken = default)
        {
            var company = await _context.InsuranceCompanies.FindAsync([request.InsuranceCompanyId], cancellationToken);
            if (company == null)
            {
                return Result.Failure<InsurancePlanResponse>(BillingErrors.InsuranceCompanyNotFound);
            }

            var plan = new InsurancePlan
            {
                Id = Guid.CreateVersion7(),
                InsuranceCompanyId = request.InsuranceCompanyId,
                PlanName = request.PlanName.Trim(),
                NetworkTier = request.NetworkTier.Trim(),
                CoveragePercentage = request.CoveragePercentage,
                FixedCoPayEGP = request.FixedCoPayEGP,
                AnnualDeductibleEGP = request.AnnualDeductibleEGP,
                MaxAnnualBenefitEGP = request.MaxAnnualBenefitEGP,
                RequiresPriorAuthForSurgery = request.RequiresPriorAuthForSurgery,
                RequiresPriorAuthForRadiology = request.RequiresPriorAuthForRadiology,
                IsActive = true
            };

            await _context.InsurancePlans.AddAsync(plan, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new InsurancePlanResponse(
                Id: plan.Id,
                InsuranceCompanyId: plan.InsuranceCompanyId,
                PlanName: plan.PlanName,
                NetworkTier: plan.NetworkTier,
                CoveragePercentage: plan.CoveragePercentage,
                FixedCoPayEGP: plan.FixedCoPayEGP,
                AnnualDeductibleEGP: plan.AnnualDeductibleEGP,
                MaxAnnualBenefitEGP: plan.MaxAnnualBenefitEGP,
                RequiresPriorAuthForSurgery: plan.RequiresPriorAuthForSurgery,
                RequiresPriorAuthForRadiology: plan.RequiresPriorAuthForRadiology,
                IsActive: plan.IsActive
            ));
        }

        public async Task<Result<PatientInsurancePolicyResponse>> EnrollPatientPolicyAsync(Guid patientId, EnrollPatientPolicyRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FindAsync([patientId], cancellationToken);
            if (patient == null)
            {
                return Result.Failure<PatientInsurancePolicyResponse>(PatientErrors.NotFound);
            }

            var plan = await _context.InsurancePlans
                .Include(p => p.InsuranceCompany)
                .FirstOrDefaultAsync(p => p.Id == request.InsurancePlanId, cancellationToken);

            if (plan == null)
            {
                return Result.Failure<PatientInsurancePolicyResponse>(BillingErrors.InsurancePlanNotFound);
            }

            var policy = new PatientInsurancePolicy
            {
                Id = Guid.CreateVersion7(),
                PatientId = patientId,
                InsurancePlanId = request.InsurancePlanId,
                PolicyNumber = request.PolicyNumber.Trim(),
                MemberId = request.MemberId.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                AccumulatedDeductiblePaidEGP = 0.0m,
                IsActive = true
            };

            await _context.PatientInsurancePolicies.AddAsync(policy, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientInsurancePolicyResponse(
                Id: policy.Id,
                PatientId: policy.PatientId,
                InsurancePlanId: policy.InsurancePlanId,
                InsuranceCompanyName: plan.InsuranceCompany?.CompanyName ?? string.Empty,
                PlanName: plan.PlanName,
                PolicyNumber: policy.PolicyNumber,
                MemberId: policy.MemberId,
                StartDate: policy.StartDate,
                EndDate: policy.EndDate,
                CoveragePercentage: plan.CoveragePercentage,
                FixedCoPayEGP: plan.FixedCoPayEGP,
                AccumulatedDeductiblePaidEGP: policy.AccumulatedDeductiblePaidEGP,
                IsActive: policy.IsActive
            ));
        }

        public async Task<Result<IReadOnlyList<PatientInsurancePolicyResponse>>> GetPatientPoliciesAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var policies = await _context.PatientInsurancePolicies
                .Include(p => p.InsurancePlan).ThenInclude(plan => plan!.InsuranceCompany)
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.IsActive).ThenBy(p => p.EndDate)
                .ToListAsync(cancellationToken);

            var result = policies.Select(p => new PatientInsurancePolicyResponse(
                Id: p.Id,
                PatientId: p.PatientId,
                InsurancePlanId: p.InsurancePlanId,
                InsuranceCompanyName: p.InsurancePlan?.InsuranceCompany?.CompanyName ?? string.Empty,
                PlanName: p.InsurancePlan?.PlanName ?? string.Empty,
                PolicyNumber: p.PolicyNumber,
                MemberId: p.MemberId,
                StartDate: p.StartDate,
                EndDate: p.EndDate,
                CoveragePercentage: p.InsurancePlan?.CoveragePercentage ?? 0m,
                FixedCoPayEGP: p.InsurancePlan?.FixedCoPayEGP ?? 0m,
                AccumulatedDeductiblePaidEGP: p.AccumulatedDeductiblePaidEGP,
                IsActive: p.IsActive
            )).ToList();

            return Result.Success<IReadOnlyList<PatientInsurancePolicyResponse>>(result);
        }

        #endregion

        #region Charge Capture & Aggregation

        public async Task<Result<BillingChargeResponse>> CaptureChargeAsync(CreateBillingChargeRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FindAsync([request.PatientId], cancellationToken);
            if (patient == null)
            {
                return Result.Failure<BillingChargeResponse>(PatientErrors.NotFound);
            }

            var totalAmount = request.Quantity * request.UnitPriceEGP;

            var charge = new BillingChargeItem
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                EncounterId = request.EncounterId,
                EmergencyVisitId = request.EmergencyVisitId,
                StayId = request.StayId,
                SurgeryBookingId = request.SurgeryBookingId,
                Category = request.Category,
                ServiceCode = request.ServiceCode.Trim(),
                Description = request.Description.Trim(),
                Quantity = request.Quantity,
                UnitPriceEGP = request.UnitPriceEGP,
                TotalAmountEGP = totalAmount,
                ChargedAt = DateTime.UtcNow,
                IsBilled = false
            };

            await _context.BillingChargeItems.AddAsync(charge, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new BillingChargeResponse(
                Id: charge.Id,
                PatientId: charge.PatientId,
                EncounterId: charge.EncounterId,
                EmergencyVisitId: charge.EmergencyVisitId,
                StayId: charge.StayId,
                SurgeryBookingId: charge.SurgeryBookingId,
                Category: charge.Category,
                ServiceCode: charge.ServiceCode,
                Description: charge.Description,
                Quantity: charge.Quantity,
                UnitPriceEGP: charge.UnitPriceEGP,
                TotalAmountEGP: charge.TotalAmountEGP,
                ChargedAt: charge.ChargedAt,
                IsBilled: charge.IsBilled,
                InvoiceId: charge.InvoiceId
            ));
        }

        public async Task<Result<IReadOnlyList<BillingChargeResponse>>> GetUnbilledChargesForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var charges = await _context.BillingChargeItems
                .Where(c => c.PatientId == patientId && !c.IsBilled)
                .OrderBy(c => c.ChargedAt)
                .ToListAsync(cancellationToken);

            var result = charges.Select(c => new BillingChargeResponse(
                Id: c.Id,
                PatientId: c.PatientId,
                EncounterId: c.EncounterId,
                EmergencyVisitId: c.EmergencyVisitId,
                StayId: c.StayId,
                SurgeryBookingId: c.SurgeryBookingId,
                Category: c.Category,
                ServiceCode: c.ServiceCode,
                Description: c.Description,
                Quantity: c.Quantity,
                UnitPriceEGP: c.UnitPriceEGP,
                TotalAmountEGP: c.TotalAmountEGP,
                ChargedAt: c.ChargedAt,
                IsBilled: c.IsBilled,
                InvoiceId: c.InvoiceId
            )).ToList();

            return Result.Success<IReadOnlyList<BillingChargeResponse>>(result);
        }

        #endregion

        #region Medical Claim Generation & Adjudication Splitter

        public async Task<Result<MedicalClaimResponse>> GenerateClaimAsync(GenerateMedicalClaimRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<MedicalClaimResponse>(PatientErrors.NotFound);
            }

            var policy = await _context.PatientInsurancePolicies
                .Include(p => p.InsurancePlan).ThenInclude(plan => plan!.InsuranceCompany)
                .FirstOrDefaultAsync(p => p.Id == request.PatientInsurancePolicyId, cancellationToken);

            if (policy == null || !policy.IsActive)
            {
                return Result.Failure<MedicalClaimResponse>(BillingErrors.PolicyNotFound);
            }

            var monthPrefix = $"CLM-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.MedicalClaims
                .IgnoreQueryFilters()
                .CountAsync(c => c.ClaimNumber.StartsWith(monthPrefix), cancellationToken);

            var claimNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";
            decimal totalClaimAmount = 0m;

            var claimItems = new List<MedicalClaimItem>();
            foreach (var itemReq in request.Items)
            {
                var total = itemReq.Quantity * itemReq.UnitPriceEGP;
                totalClaimAmount += total;

                claimItems.Add(new MedicalClaimItem
                {
                    Id = Guid.NewGuid(),
                    Category = itemReq.Category,
                    ServiceCode = itemReq.ServiceCode.Trim(),
                    Description = itemReq.Description.Trim(),
                    Quantity = itemReq.Quantity,
                    UnitPriceEGP = itemReq.UnitPriceEGP,
                    TotalAmountEGP = total,
                    ApprovedAmountEGP = total,
                    IsCovered = true
                });
            }

            var claim = new MedicalClaim
            {
                Id = Guid.CreateVersion7(),
                ClaimNumber = claimNumber,
                PatientId = request.PatientId,
                PatientInsurancePolicyId = request.PatientInsurancePolicyId,
                EncounterId = request.EncounterId,
                EmergencyVisitId = request.EmergencyVisitId,
                PrimaryIcd10Code = request.PrimaryIcd10Code.Trim(),
                PrimaryDiagnosis = request.PrimaryDiagnosis.Trim(),
                SecondaryIcd10Code = request.SecondaryIcd10Code?.Trim(),
                Status = ClaimStatus.Submitted,
                TotalClaimAmountEGP = totalClaimAmount,
                ApprovedAmountEGP = 0m,
                PatientShareEGP = totalClaimAmount, // Initially unadjudicated
                InsuranceShareEGP = 0m,
                SubmittedAt = DateTime.UtcNow,
                Items = claimItems
            };

            await _context.MedicalClaims.AddAsync(claim, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapClaimToResponse(claim, patient.User?.FullName ?? "Unknown", patient.MedicalRecordNumber, policy.InsurancePlan?.InsuranceCompany?.CompanyName ?? string.Empty, policy.PolicyNumber, policy.MemberId));
        }

        public async Task<Result<MedicalClaimResponse>> GetClaimByIdAsync(Guid claimId, CancellationToken cancellationToken = default)
        {
            var claim = await _context.MedicalClaims
                .Include(c => c.Patient).ThenInclude(p => p!.User)
                .Include(c => c.PatientInsurancePolicy).ThenInclude(p => p!.InsurancePlan).ThenInclude(plan => plan!.InsuranceCompany)
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);

            if (claim == null)
            {
                return Result.Failure<MedicalClaimResponse>(BillingErrors.ClaimNotFound);
            }

            var patientName = claim.Patient?.User?.FullName ?? "Unknown";
            var mrn = claim.Patient?.MedicalRecordNumber ?? string.Empty;
            var compName = claim.PatientInsurancePolicy?.InsurancePlan?.InsuranceCompany?.CompanyName ?? string.Empty;
            var polNum = claim.PatientInsurancePolicy?.PolicyNumber ?? string.Empty;
            var memId = claim.PatientInsurancePolicy?.MemberId ?? string.Empty;

            return Result.Success(MapClaimToResponse(claim, patientName, mrn, compName, polNum, memId));
        }

        public async Task<Result<MedicalClaimResponse>> AdjudicateClaimAsync(Guid claimId, AdjudicateClaimRequest request, CancellationToken cancellationToken = default)
        {
            var claim = await _context.MedicalClaims
                .Include(c => c.Patient).ThenInclude(p => p!.User)
                .Include(c => c.PatientInsurancePolicy).ThenInclude(p => p!.InsurancePlan).ThenInclude(plan => plan!.InsuranceCompany)
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);

            if (claim == null)
            {
                return Result.Failure<MedicalClaimResponse>(BillingErrors.ClaimNotFound);
            }

            if (claim.Status == ClaimStatus.Approved || claim.Status == ClaimStatus.Paid)
            {
                return Result.Failure<MedicalClaimResponse>(BillingErrors.ClaimAlreadyAdjudicated);
            }

            claim.AdjudicatedAt = DateTime.UtcNow;

            if (!request.IsApproved)
            {
                claim.Status = ClaimStatus.Rejected;
                claim.ApprovedAmountEGP = 0m;
                claim.InsuranceShareEGP = 0m;
                claim.PatientShareEGP = claim.TotalClaimAmountEGP;
                claim.DenialReasonCode = request.DenialReasonCode?.Trim() ?? "DEN-GEN: General Exclusion";
                claim.DenialNotes = request.DenialNotes?.Trim();
            }
            else
            {
                var plan = claim.PatientInsurancePolicy?.InsurancePlan;
                var coveragePct = plan?.CoveragePercentage ?? 80m;
                var fixedCoPay = plan?.FixedCoPayEGP ?? 0m;

                var approvedTotal = request.ApprovedAmountEGP ?? claim.TotalClaimAmountEGP;
                claim.ApprovedAmountEGP = approvedTotal;

                // Mathematical Adjudication Split:
                // Insurance Share = (ApprovedAmount * (CoveragePct / 100)) - FixedCoPay
                var grossInsurance = approvedTotal * (coveragePct / 100.0m);
                var insuranceShare = Math.Max(0m, grossInsurance - fixedCoPay);
                var patientShare = claim.TotalClaimAmountEGP - insuranceShare;

                claim.InsuranceShareEGP = Math.Round(insuranceShare, 2);
                claim.PatientShareEGP = Math.Round(patientShare, 2);
                claim.Status = ClaimStatus.Approved;
                claim.DenialReasonCode = null;
                claim.DenialNotes = null;
            }

            await _context.SaveChangesAsync(cancellationToken);

            var patientName = claim.Patient?.User?.FullName ?? "Unknown";
            var mrn = claim.Patient?.MedicalRecordNumber ?? string.Empty;
            var compName = claim.PatientInsurancePolicy?.InsurancePlan?.InsuranceCompany?.CompanyName ?? string.Empty;
            var polNum = claim.PatientInsurancePolicy?.PolicyNumber ?? string.Empty;
            var memId = claim.PatientInsurancePolicy?.MemberId ?? string.Empty;

            return Result.Success(MapClaimToResponse(claim, patientName, mrn, compName, polNum, memId));
        }

        public async Task<Result<MedicalClaimResponse>> AppealClaimAsync(Guid claimId, AppealClaimRequest request, CancellationToken cancellationToken = default)
        {
            var claim = await _context.MedicalClaims
                .Include(c => c.Patient).ThenInclude(p => p!.User)
                .Include(c => c.PatientInsurancePolicy).ThenInclude(p => p!.InsurancePlan).ThenInclude(plan => plan!.InsuranceCompany)
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == claimId, cancellationToken);

            if (claim == null)
            {
                return Result.Failure<MedicalClaimResponse>(BillingErrors.ClaimNotFound);
            }

            if (claim.Status != ClaimStatus.Rejected && claim.Status != ClaimStatus.PartiallyApproved)
            {
                return Result.Failure<MedicalClaimResponse>(BillingErrors.ClaimNotDenied);
            }

            claim.Status = ClaimStatus.Appealed;
            claim.AppealNotes = request.AppealNotes.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            var patientName = claim.Patient?.User?.FullName ?? "Unknown";
            var mrn = claim.Patient?.MedicalRecordNumber ?? string.Empty;
            var compName = claim.PatientInsurancePolicy?.InsurancePlan?.InsuranceCompany?.CompanyName ?? string.Empty;
            var polNum = claim.PatientInsurancePolicy?.PolicyNumber ?? string.Empty;
            var memId = claim.PatientInsurancePolicy?.MemberId ?? string.Empty;

            return Result.Success(MapClaimToResponse(claim, patientName, mrn, compName, polNum, memId));
        }

        #endregion

        #region Multi-Tender POS Payment Processing

        public async Task<Result<PatientReceiptResponse>> CollectInvoicePaymentAsync(Guid invoiceId, string collectorUserId, CollectInvoicePaymentRequest request, CancellationToken cancellationToken = default)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Patient).ThenInclude(p => p!.User)
                .FirstOrDefaultAsync(i => i.Id == invoiceId, cancellationToken);

            if (invoice == null)
            {
                return Result.Failure<PatientReceiptResponse>(BillingErrors.InvoiceNotFound);
            }

            var remaining = invoice.FinalAmountEGP - invoice.PaidAmountEGP;
            if (request.AmountPaidEGP <= 0 || request.AmountPaidEGP > remaining + 0.01m)
            {
                return Result.Failure<PatientReceiptResponse>(BillingErrors.InvalidPaymentAmount);
            }

            var monthPrefix = $"RCT-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.PatientReceipts
                .IgnoreQueryFilters()
                .CountAsync(r => r.ReceiptNumber.StartsWith(monthPrefix), cancellationToken);

            var receiptNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";
            var collector = await _context.Users.FindAsync([collectorUserId], cancellationToken);

            var receipt = new PatientReceipt
            {
                Id = Guid.CreateVersion7(),
                ReceiptNumber = receiptNumber,
                InvoiceId = invoiceId,
                PatientId = invoice.PatientId,
                AmountPaidEGP = request.AmountPaidEGP,
                PaymentMethod = request.PaymentMethod,
                TransactionReference = request.TransactionReference?.Trim(),
                CollectedByUserId = collectorUserId,
                PaidAt = DateTime.UtcNow,
                ReceiptNotes = request.ReceiptNotes?.Trim()
            };

            await _context.PatientReceipts.AddAsync(receipt, cancellationToken);

            invoice.PaidAmountEGP += request.AmountPaidEGP;
            if (invoice.PaidAmountEGP >= invoice.FinalAmountEGP)
            {
                invoice.Status = InvoiceStatus.Paid;
            }
            else
            {
                invoice.Status = InvoiceStatus.Partial;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientReceiptResponse(
                Id: receipt.Id,
                ReceiptNumber: receipt.ReceiptNumber,
                InvoiceId: receipt.InvoiceId,
                PatientId: receipt.PatientId,
                PatientName: invoice.Patient?.User?.FullName ?? "Unknown",
                AmountPaidEGP: receipt.AmountPaidEGP,
                PaymentMethod: receipt.PaymentMethod,
                TransactionReference: receipt.TransactionReference,
                CollectedByName: collector?.FullName,
                PaidAt: receipt.PaidAt,
                ReceiptNotes: receipt.ReceiptNotes
            ));
        }

        #endregion

        #region Printable Bilingual Tax Invoice with QR Verification

        public async Task<Result<TaxInvoicePrintResponse>> GenerateTaxInvoicePrintAsync(Guid invoiceId, CancellationToken cancellationToken = default)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Patient).ThenInclude(p => p!.User)
                .Include(i => i.Clinic)
                .Include(i => i.ServiceType)
                .FirstOrDefaultAsync(i => i.Id == invoiceId, cancellationToken);

            if (invoice == null)
            {
                return Result.Failure<TaxInvoicePrintResponse>(BillingErrors.InvoiceNotFound);
            }

            var receipts = await _context.PatientReceipts
                .Include(r => r.CollectedByUser)
                .Where(r => r.InvoiceId == invoiceId)
                .OrderBy(r => r.PaidAt)
                .ToListAsync(cancellationToken);

            var charges = await _context.BillingChargeItems
                .Where(c => c.InvoiceId == invoiceId)
                .OrderBy(c => c.ChargedAt)
                .ToListAsync(cancellationToken);

            var patientName = invoice.Patient?.User?.FullName ?? "Unknown Patient";
            var mrn = invoice.Patient?.MedicalRecordNumber ?? "-";
            var clinicName = invoice.Clinic?.Name ?? "CurexMind Specialized Medical Center";
            var taxNum = "EG-TAX-30492817";

            var receiptResponses = receipts.Select(r => new PatientReceiptResponse(
                Id: r.Id,
                ReceiptNumber: r.ReceiptNumber,
                InvoiceId: r.InvoiceId,
                PatientId: r.PatientId,
                PatientName: patientName,
                AmountPaidEGP: r.AmountPaidEGP,
                PaymentMethod: r.PaymentMethod,
                TransactionReference: r.TransactionReference,
                CollectedByName: r.CollectedByUser?.FullName,
                PaidAt: r.PaidAt,
                ReceiptNotes: r.ReceiptNotes
            )).ToList();

            var chargeResponses = charges.Select(c => new BillingChargeResponse(
                Id: c.Id,
                PatientId: c.PatientId,
                EncounterId: c.EncounterId,
                EmergencyVisitId: c.EmergencyVisitId,
                StayId: c.StayId,
                SurgeryBookingId: c.SurgeryBookingId,
                Category: c.Category,
                ServiceCode: c.ServiceCode,
                Description: c.Description,
                Quantity: c.Quantity,
                UnitPriceEGP: c.UnitPriceEGP,
                TotalAmountEGP: c.TotalAmountEGP,
                ChargedAt: c.ChargedAt,
                IsBilled: c.IsBilled,
                InvoiceId: c.InvoiceId
            )).ToList();

            var remaining = Math.Max(0m, invoice.FinalAmountEGP - invoice.PaidAmountEGP);

            // Mock Egyptian Tax Authority TLV Base64 QR code
            var qrRawData = $"{clinicName}|{taxNum}|{invoice.InvoiceDate:yyyy-MM-dd HH:mm}|{invoice.FinalAmountEGP:F2}|{invoice.DiscountEGP:F2}";
            var qrBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrRawData));

            var itemRows = $"<tr><td>{invoice.ServiceType?.Name ?? "Medical Consultation & Care"}</td><td>{invoice.TotalAmountEGP:F2} EGP</td><td>1</td><td><strong>{invoice.TotalAmountEGP:F2} EGP</strong></td></tr>";

            var receiptRows = string.Join("", receipts.Select(r =>
                $"<tr><td>{r.ReceiptNumber}</td><td>{r.PaidAt:yyyy-MM-dd HH:mm}</td><td>{r.PaymentMethod} ({r.TransactionReference ?? "-"})</td><td><strong>{r.AmountPaidEGP:F2} EGP</strong></td><td>{r.CollectedByUser?.FullName ?? "-"}</td></tr>"
            ));

            var html = $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
<meta charset='utf-8'/>
<title>فاتورة ضريبية رسمية - {invoice.InvoiceNumber}</title>
<style>
body {{ font-family: 'Segoe UI', Tahoma, sans-serif; margin: 30px; color: #2c3e50; line-height: 1.5; }}
.header {{ text-align: center; border-bottom: 3px solid #16a085; padding-bottom: 15px; }}
.info-table {{ width: 100%; margin: 15px 0; border: none; }}
.info-table td {{ border: none; padding: 4px 8px; font-size: 13px; }}
table.items {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
table.items th, table.items td {{ border: 1px solid #bdc3c7; padding: 8px 12px; text-align: right; font-size: 13px; }}
table.items th {{ background-color: #ecf0f1; }}
.summary-box {{ float: left; width: 45%; background-color: #f9f9f9; border: 1px solid #ddd; padding: 15px; border-radius: 4px; }}
.qr-box {{ float: right; width: 45%; text-align: center; }}
.clear {{ clear: both; }}
.footer {{ margin-top: 40px; text-align: center; font-size: 11px; color: #7f8c8d; border-top: 1px solid #eee; padding-top: 10px; }}
</style>
</head>
<body>
<div class='header'>
  <h2>{clinicName}</h2>
  <h3>فاتورة ضريبية إلكترونية معتمدة / Electronic Tax Invoice</h3>
  <p><strong>رقم الفاتورة:</strong> {invoice.InvoiceNumber} | <strong>الرقم الضريبي:</strong> {taxNum} | <strong>التاريخ:</strong> {invoice.InvoiceDate:yyyy-MM-dd HH:mm}</p>
</div>

<table class='info-table'>
  <tr>
    <td><strong>اسم المريض / Patient:</strong> {patientName}</td>
    <td><strong>الرقم الطبي / MRN:</strong> {mrn}</td>
  </tr>
  <tr>
    <td><strong>حالة الفاتورة / Status:</strong> {invoice.Status}</td>
    <td><strong>تاريخ الاستحقاق / Due Date:</strong> {invoice.DueDate:yyyy-MM-dd}</td>
  </tr>
</table>

<h4>تفاصيل الخدمات الطبية / Itemized Clinical Services</h4>
<table class='items'>
  <thead>
    <tr><th>الخدمة / Service</th><th>سعر الوحدة / Unit Price</th><th>الكمية / Qty</th><th>الإجمالي / Total</th></tr>
  </thead>
  <tbody>
    {itemRows}
  </tbody>
</table>

<h4>سجل المدفوعات ونقاط البيع / Payment Tender & POS Receipts</h4>
<table class='items'>
  <thead>
    <tr><th>رقم الإيصال</th><th>التاريخ</th><th>طريقة الدفع</th><th>المبلغ المدفوع</th><th>المحصل</th></tr>
  </thead>
  <tbody>
    {receiptRows}
  </tbody>
</table>

<div class='summary-box'>
  <p><strong>إجمالي الخدمات:</strong> {invoice.TotalAmountEGP:F2} EGP</p>
  <p><strong>الخصم:</strong> -{invoice.DiscountEGP:F2} EGP</p>
  <hr/>
  <p style='font-size:16px;'><strong>صافي المبلغ المطلوب:</strong> {invoice.FinalAmountEGP:F2} EGP</p>
  <p style='color:green;'><strong>إجمالي المدفوع:</strong> {invoice.PaidAmountEGP:F2} EGP</p>
  <p style='color:red;'><strong>المتبقي:</strong> {remaining:F2} EGP</p>
</div>

<div class='qr-box'>
  <p><strong>رمز التحقق الضريبي (QR Code):</strong></p>
  <div style='background-color:#eee; padding:15px; display:inline-block; border:1px dashed #999; font-family:monospace; font-size:10px; max-width:260px; word-break:break-all;'>
    {qrBase64}
  </div>
  <p style='font-size:11px; color:#555;'>متوافق مع منظومة الفاتورة الإلكترونية لمصلحة الضرائب المصرية</p>
</div>

<div class='clear'></div>
<div class='footer'>
  <p>مركز كيوركس مايند الطبي المتخصص — CurexMind Integrated Healthcare Management System</p>
</div>
</body>
</html>";

            return Result.Success(new TaxInvoicePrintResponse(
                InvoiceId: invoice.Id,
                InvoiceNumber: invoice.InvoiceNumber,
                PatientName: patientName,
                MedicalRecordNumber: mrn,
                ClinicName: clinicName,
                ClinicTaxNumber: taxNum,
                InvoiceDate: invoice.InvoiceDate,
                TotalAmountEGP: invoice.FinalAmountEGP,
                DiscountAmountEGP: invoice.DiscountEGP,
                TaxAmountEGP: 0m,
                InsuranceShareEGP: 0m,
                PatientShareEGP: invoice.FinalAmountEGP,
                AmountPaidEGP: invoice.PaidAmountEGP,
                RemainingBalanceEGP: remaining,
                ItemizedCharges: chargeResponses,
                Receipts: receiptResponses,
                QrCodeBase64: qrBase64,
                PrintableHtmlInvoice: html
            ));
        }

        #endregion

        #region Private Helpers

        private static MedicalClaimResponse MapClaimToResponse(MedicalClaim c, string patientName, string mrn, string compName, string polNum, string memId)
        {
            var itemResponses = c.Items.Select(i => new MedicalClaimItemResponse(
                Id: i.Id,
                Category: i.Category,
                ServiceCode: i.ServiceCode,
                Description: i.Description,
                Quantity: i.Quantity,
                UnitPriceEGP: i.UnitPriceEGP,
                TotalAmountEGP: i.TotalAmountEGP,
                ApprovedAmountEGP: i.ApprovedAmountEGP,
                IsCovered: i.IsCovered
            )).ToList();

            return new MedicalClaimResponse(
                Id: c.Id,
                ClaimNumber: c.ClaimNumber,
                PatientId: c.PatientId,
                PatientName: patientName,
                MedicalRecordNumber: mrn,
                PatientInsurancePolicyId: c.PatientInsurancePolicyId,
                InsuranceCompanyName: compName,
                PolicyNumber: polNum,
                MemberId: memId,
                EncounterId: c.EncounterId,
                EmergencyVisitId: c.EmergencyVisitId,
                PrimaryIcd10Code: c.PrimaryIcd10Code,
                PrimaryDiagnosis: c.PrimaryDiagnosis,
                SecondaryIcd10Code: c.SecondaryIcd10Code,
                Status: c.Status,
                TotalClaimAmountEGP: c.TotalClaimAmountEGP,
                ApprovedAmountEGP: c.ApprovedAmountEGP,
                PatientShareEGP: c.PatientShareEGP,
                InsuranceShareEGP: c.InsuranceShareEGP,
                DenialReasonCode: c.DenialReasonCode,
                DenialNotes: c.DenialNotes,
                AppealNotes: c.AppealNotes,
                SubmittedAt: c.SubmittedAt,
                AdjudicatedAt: c.AdjudicatedAt,
                Items: itemResponses
            );
        }

        #endregion
    }
}
