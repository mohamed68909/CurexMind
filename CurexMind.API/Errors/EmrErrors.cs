using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class EmrErrors
    {
        public static readonly Error ProblemNotFound =
            new("Emr.ProblemNotFound", "The specified clinical problem was not found.");

        public static readonly Error AlertNotFound =
            new("Emr.AlertNotFound", "The specified CDSS alert was not found.");

        public static readonly Error AlertAlreadyAcknowledged =
            new("Emr.AlertAlreadyAcknowledged", "The specified CDSS alert has already been acknowledged.");

        public static readonly Error CarePlanNotFound =
            new("Emr.CarePlanNotFound", "The specified chronic care plan was not found.");

        public static readonly Error HandoverNotFound =
            new("Emr.HandoverNotFound", "The specified SBAR handover note was not found.");
    }
}
