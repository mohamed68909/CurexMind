using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class QualityErrors
    {
        public static readonly Error IncidentNotFound =
            new("Quality.IncidentNotFound", "The specified patient safety incident was not found.");

        public static readonly Error RcaAlreadyExists =
            new("Quality.RcaAlreadyExists", "Root Cause Analysis (RCA) has already been documented for this incident.");

        public static readonly Error CapaNotFound =
            new("Quality.CapaNotFound", "The specified Corrective and Preventive Action (CAPA) was not found.");

        public static readonly Error HaiRecordNotFound =
            new("Quality.HaiRecordNotFound", "The specified Healthcare-Associated Infection (HAI) surveillance record was not found.");

        public static readonly Error AspPreAuthNotFound =
            new("Quality.AspPreAuthNotFound", "The specified Antimicrobial Stewardship (ASP) pre-authorization request was not found.");

        public static readonly Error InvalidAspStatus =
            new("Quality.InvalidAspStatus", "The ASP pre-authorization request is not in a valid status for review.");
    }
}
