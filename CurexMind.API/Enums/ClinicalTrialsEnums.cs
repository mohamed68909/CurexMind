namespace CurexMind.API.Enums
{
    public enum TrialPhase
    {
        PhaseI = 1,
        PhaseII = 2,
        PhaseIII = 3,
        PhaseIV = 4,
        Observational = 5
    }

    public enum TrialStatus
    {
        Draft = 1,
        Recruiting = 2,
        Active = 3,
        Suspended = 4,
        Completed = 5,
        Terminated = 6
    }

    public enum SubjectEnrollmentStatus
    {
        Screened = 1,
        Enrolled = 2,
        Randomized = 3,
        Active = 4,
        Completed = 5,
        Withdrawn = 6,
        ScreenFailure = 7
    }

    public enum AdverseEventSeverity
    {
        Mild = 1,
        Moderate = 2,
        Severe = 3,
        LifeThreatening = 4,
        Death = 5
    }

    public enum AdverseEventCausality
    {
        Unrelated = 1,
        Unlikely = 2,
        Possible = 3,
        Probable = 4,
        Definite = 5
    }

    public enum BioSpecimenType
    {
        WholeBlood = 1,
        Serum = 2,
        Plasma = 3,
        DnaRna = 4,
        TissueBiopsy = 5,
        Urine = 6,
        Csf = 7
    }

    public enum BioSpecimenStatus
    {
        Stored = 1,
        CheckedOut = 2,
        Consumed = 3,
        Disposed = 4
    }
}
