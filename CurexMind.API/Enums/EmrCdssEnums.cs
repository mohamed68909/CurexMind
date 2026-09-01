namespace CurexMind.API.Enums
{
    public enum CdssAlertSeverity
    {
        Informational = 1,
        Moderate = 2,
        SevereWarning = 3,
        CriticalHighRisk = 4
    }

    public enum CdssRuleType
    {
        SepsisEarlyWarning_qSOFA = 1,
        AcuteKidneyInjury_AKI = 2,
        DrugDiseaseContraindication = 3,
        PediatricDoseSafetyGuardrail = 4,
        VitalSignDeterioration_NEWS = 5
    }

    public enum ProblemStatus
    {
        Active = 1,
        Controlled = 2,
        Resolved = 3,
        Inactive = 4
    }

    public enum AllergyReactionSeverity
    {
        Mild = 1,
        Moderate = 2,
        Severe = 3,
        LifeThreateningAnaphylaxis = 4
    }

    public enum ChronicCareCondition
    {
        Type2DiabetesMelitus = 1,
        Hypertension = 2,
        ChronicKidneyDisease = 3,
        HeartFailure = 4,
        Asthma_COPD = 5,
        IschemicHeartDisease = 6
    }

    public enum TimelineEventType
    {
        ClinicalEncounter = 1,
        VitalSignsRecorded = 2,
        LabResultVerified = 3,
        RadiologyReportApproved = 4,
        SurgicalOperationPerformed = 5,
        MedicationDispensed = 6,
        EmergencyVisitArrived = 7,
        ProblemDiagnosed = 8,
        CarePlanInitiated = 9
    }
}
