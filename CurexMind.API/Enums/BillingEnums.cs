namespace CurexMind.API.Enums
{
    public enum ClaimStatus
    {
        Draft = 1,
        Submitted = 2,
        UnderReview = 3,
        Approved = 4,
        PartiallyApproved = 5,
        Rejected = 6,
        Appealed = 7,
        Paid = 8
    }

    public enum PaymentTenderType
    {
        Cash = 1,
        CreditCard = 2,
        DebitCard = 3,
        ElectronicWallet = 4, // Vodafone Cash, InstaPay, Fawry
        BankTransfer = 5,
        InsuranceCover = 6
    }

    public enum ChargeCategory
    {
        Consultation = 1,
        InpatientStay = 2,
        SurgeryAndAnesthesia = 3,
        Laboratory = 4,
        Radiology = 5,
        Pharmacy = 6,
        NursingAndConsumables = 7,
        EmergencyTriage = 8
    }

    public enum PriorAuthStatus
    {
        NotRequired = 1,
        PendingSubmission = 2,
        Approved = 3,
        Denied = 4,
        Expired = 5
    }
}
