using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class EmpiErrors
    {
        public static readonly Error DuplicateMatchNotFound =
            new("Empi.DuplicateMatchNotFound", "The specified potential duplicate patient match was not found.");

        public static readonly Error InvalidMergeTarget =
            new("Empi.InvalidMergeTarget", "A patient record cannot be merged into itself.");

        public static readonly Error PatientAlreadyMerged =
            new("Empi.PatientAlreadyMerged", "The source patient record has already been merged.");

        public static readonly Error MergeAuditNotFound =
            new("Empi.MergeAuditNotFound", "The specified merge audit record was not found.");

        public static readonly Error ProxyAccessNotFound =
            new("Portal.ProxyAccessNotFound", "The specified patient proxy authorization was not found.");

        public static readonly Error ProxyAccessDenied =
            new("Portal.ProxyAccessDenied", "User does not have active proxy authorization for this patient.");

        public static readonly Error MessageNotFound =
            new("Portal.MessageNotFound", "The specified portal secure message was not found.");
    }
}
