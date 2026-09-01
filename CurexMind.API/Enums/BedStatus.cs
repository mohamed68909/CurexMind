namespace CurexMind.API.Enums
{
    public enum BedStatus
    {
        Available = 1,
        Occupied = 2,
        Reserved = 3,
        Dirty = 4,
        InCleaning = 5,
        Maintenance = 6,
        OutOfService = 7
    }

    public enum MarStatus
    {
        Scheduled = 1,
        Given = 2,
        Refused = 3,
        Held = 4,
        Missed = 5
    }

    public enum DischargeType
    {
        Routine = 1,
        Transferred = 2,
        AgainstMedicalAdvice = 3,
        Deceased = 4
    }

    public enum DischargeClearanceStatus
    {
        Pending = 1,
        Approved = 2,
        Waived = 3
    }
}
