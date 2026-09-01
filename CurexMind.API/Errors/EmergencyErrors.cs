using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class EmergencyErrors
    {
        public static readonly Error VisitNotFound =
            new("Emergency.VisitNotFound", "The specified emergency department visit was not found.");

        public static readonly Error VisitAlreadyDisposed =
            new("Emergency.VisitAlreadyDisposed", "The emergency visit has already been concluded with a final disposition.");

        public static readonly Error StatOrderNotFound =
            new("Emergency.StatOrderNotFound", "The specified emergency stat order was not found.");

        public static readonly Error StatOrderAlreadyExecuted =
            new("Emergency.StatOrderAlreadyExecuted", "The stat order has already been executed.");

        public static readonly Error PatientAlreadyHasActiveVisit =
            new("Emergency.PatientAlreadyHasActiveVisit", "The patient already has an active emergency department visit in progress.");
    }
}
