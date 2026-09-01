namespace CurexMind.API.Enums
{
    public enum AppointmentStatus
    {
        Confirmed = 1,
        Waiting,
        Missed,
        Cancel,
        Cancelled = Cancel,
        Completed,
        CheckedIn,
        NoShow
    }
}
