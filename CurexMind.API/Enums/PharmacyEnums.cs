namespace CurexMind.API.Enums
{
    public enum DosageForm
    {
        Tablet = 1,
        Capsule = 2,
        Syrup = 3,
        Suspension = 4,
        Injection = 5,
        IvInfusion = 6,
        Cream = 7,
        Ointment = 8,
        Inhaler = 9,
        Drops = 10,
        Suppository = 11,
        Patch = 12
    }

    public enum MedicationScheduleClass
    {
        OTC = 1,                      // Over The Counter
        RxOnly = 2,                   // Prescription Only
        ControlledScheduleII = 3,     // High potential for abuse (Morphine, Fentanyl, Pethidine)
        ControlledScheduleIII = 4,    // Moderate abuse potential (Diazepam, Tramadol, Codeine)
        HighAlertMedication = 5       // High risk of significant harm (Insulin, Heparin, Potassium IV)
    }

    public enum DispenseStatus
    {
        PendingVerification = 1,
        Verified = 2,
        Dispensed = 3,
        PartiallyDispensed = 4,
        Cancelled = 5
    }

    public enum DdiSeverity
    {
        Contraindicated = 1, // Never co-administer
        Major = 2,           // Significant risk; requires intervention or alternative
        Moderate = 3,        // Monitor therapy
        Minor = 4            // Minimal clinical significance
    }
}
