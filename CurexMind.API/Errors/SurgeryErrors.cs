using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class SurgeryErrors
    {
        public static readonly Error SurgeryNotFound =
            new("Surgery.NotFound", "The specified surgery booking was not found.");

        public static readonly Error TheaterConflict =
            new("Surgery.TheaterConflict", "The selected operating theater is already booked for an overlapping time window.");

        public static readonly Error SurgeonConflict =
            new("Surgery.SurgeonConflict", "The lead surgeon is already scheduled for another surgery during this time window.");

        public static readonly Error InvalidTimeWindow =
            new("Surgery.InvalidTimeWindow", "Surgery end time must be after start time.");

        public static readonly Error PastScheduleTime =
            new("Surgery.PastScheduleTime", "Surgery cannot be scheduled in the past.");

        public static readonly Error PreOpNotCleared =
            new("Surgery.PreOpNotCleared", "Patient has not been cleared for surgery by anesthesia pre-op evaluation.");

        public static readonly Error SafetyChecklistIncomplete =
            new("Surgery.SafetyChecklistIncomplete", "The WHO surgical safety checklist must be completed in order (Sign-In -> Time-Out -> Sign-Out).");

        public static readonly Error AldreteScoreInsufficient =
            new("Surgery.AldreteScoreInsufficient", "PACU discharge criteria requires a total Aldrete score of 9 or higher.");
    }
}
