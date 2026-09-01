using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class RadiologyErrors
    {
        public static readonly Error StudyNotFound =
            new("Radiology.StudyNotFound", "The specified radiology study was not found.");

        public static readonly Error StudyAlreadyAcquired =
            new("Radiology.StudyAlreadyAcquired", "The study has already been marked as acquired.");

        public static readonly Error StudyNotAcquired =
            new("Radiology.StudyNotAcquired", "Cannot report on a study that has not yet been acquired by the radiographer.");

        public static readonly Error ReportAlreadyExists =
            new("Radiology.ReportAlreadyExists", "A diagnostic radiology report already exists for this study. Use addendum to amend.");

        public static readonly Error ReportNotFound =
            new("Radiology.ReportNotFound", "No radiology report was found for this study.");

        public static readonly Error NoCriticalAlertToAcknowledge =
            new("Radiology.NoCriticalAlertToAcknowledge", "There are no unacknowledged critical imaging alerts on this study.");
    }
}
