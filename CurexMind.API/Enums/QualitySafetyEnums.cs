namespace CurexMind.API.Enums
{
    public enum IncidentCategory
    {
        MedicationError = 1,
        PatientFall = 2,
        SurgicalComplication = 3,
        EquipmentFailure = 4,
        TransfusionReaction = 5,
        NeedleStickInjury = 6,
        IdentificationError = 7
    }

    public enum IncidentSeverity
    {
        NearMiss = 1,
        NoHarmAdverseEvent = 2,
        HarmAdverseEvent = 3,
        SentinelEvent = 4
    }

    public enum IncidentStatus
    {
        Reported = 1,
        UnderInvestigation = 2,
        RcaInProgress = 3,
        CapaImplemented = 4,
        Closed = 5
    }

    public enum HaiType
    {
        CLABSI_Bloodstream = 1,
        CAUTI_UrinaryTract = 2,
        SSI_SurgicalSite = 3,
        VAP_Pneumonia = 4,
        C_Difficile_Enteritis = 5
    }

    public enum AspRestrictionStatus
    {
        PendingApproval = 1,
        Approved = 2,
        Rejected = 3,
        AutoExpired = 4
    }

    public enum QualityAuditType
    {
        HandHygieneCompliance = 1,
        SurgicalSafetyChecklistAudit = 2,
        MedicationReconciliation = 3,
        VteProphylaxisAdherence = 4,
        PatientIdentificationAudit = 5
    }
}
