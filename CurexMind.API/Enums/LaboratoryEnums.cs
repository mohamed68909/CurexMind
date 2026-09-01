namespace CurexMind.API.Enums
{
    public enum SpecimenType
    {
        WholeBlood = 1,
        Serum = 2,
        Plasma = 3,
        Urine = 4,
        Stool = 5,
        CSF = 6,
        Sputum = 7,
        TissueBiopsy = 8,
        Swab = 9,
        SynovialFluid = 10,
        Other = 11
    }

    public enum SpecimenStatus
    {
        Ordered = 1,
        Collected = 2,
        ReceivedInLab = 3,
        Processing = 4,
        Completed = 5,
        Rejected = 6
    }

    public enum ResultFlag
    {
        Normal = 1,
        AbnormalLow = 2,
        AbnormalHigh = 3,
        CriticalPanicLow = 4,
        CriticalPanicHigh = 5
    }

    public enum SpecimenRejectionReason
    {
        None = 0,
        Hemolyzed = 1,
        Clotted = 2,
        InsufficientVolume = 3,
        ImproperContainer = 4,
        Mislabeled = 5,
        Contaminated = 6,
        DelayedTransport = 7
    }
}
