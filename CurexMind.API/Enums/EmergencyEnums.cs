namespace CurexMind.API.Enums
{
    public enum EsiTriageLevel
    {
        Level1_Resuscitation = 1, // Immediate life-saving intervention needed
        Level2_Emergent = 2,      // High risk, confused/lethargic, severe pain/distress
        Level3_Urgent = 3,        // Stable vitals, requires 2+ resources (e.g. labs + CT)
        Level4_LessUrgent = 4,    // Requires 1 resource (e.g. X-ray or stitches)
        Level5_NonUrgent = 5      // Requires 0 resources (e.g. prescription refill)
    }

    public enum EmergencyBayType
    {
        Resuscitation = 1,
        Trauma = 2,
        AcuteBed = 3,
        FastTrack = 4,
        Isolation = 5,
        Observation = 6,
        TriageArea = 7
    }

    public enum EmergencyVisitStatus
    {
        Arrived = 1,
        Triaged = 2,
        InTreatment = 3,
        AwaitingLabs = 4,
        AwaitingRadiology = 5,
        DispositionPending = 6,
        Admitted = 7,
        Discharged = 8,
        TransferredToOR = 9,
        LeftAgainstMedicalAdvice = 10,
        Deceased = 11
    }

    public enum EmergencyCodeType
    {
        CodeBlue_CardiacArrest = 1,
        CodeTrauma = 2,
        CodeStroke = 3,
        CodeSTEMI = 4,
        CodeSepsis = 5
    }

    public enum EmergencyDispositionType
    {
        DischargeHome = 1,
        AdmitToInpatientWard = 2,
        AdmitToICU = 3,
        TransferToEmergencyOR = 4,
        TransferToExternalFacility = 5,
        LeftAgainstMedicalAdvice = 6,
        DeceasedInED = 7
    }

    public enum EmergencyStatOrderType
    {
        Medication = 1,
        Laboratory = 2,
        Radiology = 3,
        NursingIntervention = 4,
        BloodTransfusion = 5
    }
}
