namespace CurexMind.API.Enums
{
    public enum ModalityType
    {
        XRay = 1,
        CT = 2,
        MRI = 3,
        Ultrasound = 4,
        Mammography = 5,
        Echocardiography = 6,
        DEXA = 7,
        PET_CT = 8,
        Fluoroscopy = 9
    }

    public enum RadiologyStudyStatus
    {
        Scheduled = 1,
        InProgress = 2,
        Acquired = 3,
        Reported = 4,
        Cancelled = 5
    }

    public enum StudyPriority
    {
        Routine = 1,
        Urgent = 2,
        Stat = 3
    }

    public enum RadsClassificationType
    {
        None = 0,
        BI_RADS = 1,    // Breast Imaging Reporting and Data System
        Lung_RADS = 2,  // Lung CT Screening Reporting and Data System
        PI_RADS = 3,    // Prostate Imaging Reporting and Data System
        TI_RADS = 4,    // Thyroid Imaging Reporting and Data System
        LI_RADS = 5     // Liver Imaging Reporting and Data System
    }
}
