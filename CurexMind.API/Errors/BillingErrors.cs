using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class BillingErrors
    {
        public static readonly Error InsuranceCompanyNotFound =
            new("Billing.InsuranceCompanyNotFound", "The specified insurance company was not found.");

        public static readonly Error InsurancePlanNotFound =
            new("Billing.InsurancePlanNotFound", "The specified insurance plan was not found.");

        public static readonly Error PolicyNotFound =
            new("Billing.PolicyNotFound", "The specified patient insurance policy was not found or is inactive.");

        public static readonly Error ClaimNotFound =
            new("Billing.ClaimNotFound", "The specified medical claim was not found.");

        public static readonly Error ClaimAlreadyAdjudicated =
            new("Billing.ClaimAlreadyAdjudicated", "The medical claim has already been adjudicated.");

        public static readonly Error ClaimNotDenied =
            new("Billing.ClaimNotDenied", "Only rejected or denied claims can be appealed.");

        public static readonly Error ChargeNotFound =
            new("Billing.ChargeNotFound", "The specified billing charge item was not found.");

        public static readonly Error InvoiceNotFound =
            new("Billing.InvoiceNotFound", "The specified invoice was not found.");

        public static readonly Error InvalidPaymentAmount =
            new("Billing.InvalidPaymentAmount", "Payment amount must be greater than zero and not exceed outstanding balance.");
    }
}
