namespace CurexMind.API.Enums
{
    public enum SurgeryStatus
    {
        Scheduled = 1,
        PreOpChecked = 2,
        InTheater = 3,
        InPACU = 4,
        Completed = 5,
        Cancelled = 6
    }

    public enum SurgeryType
    {
        Elective = 1,
        Emergency = 2,
        DayCase = 3
    }

    public enum AsaScore
    {
        ASA_I = 1,    // Normal healthy patient
        ASA_II = 2,   // Patient with mild systemic disease
        ASA_III = 3,  // Patient with severe systemic disease
        ASA_IV = 4,   // Patient with severe systemic disease that is a constant threat to life
        ASA_V = 5,    // Moribund patient not expected to survive without operation
        ASA_VI = 6,   // Declared brain-dead patient whose organs are being removed for donor purposes
        ASA_E = 7     // Emergency operation modifier
    }

    public enum MallampatiScore
    {
        Class_I = 1,   // Complete visualization of soft palate, fauces, uvula, anterior/posterior pillars
        Class_II = 2,  // Complete visualization of soft palate, fauces, uvula
        Class_III = 3, // Visualization of soft palate and base of uvula
        Class_IV = 4   // Soft palate not visible at all
    }

    public enum AnesthesiaType
    {
        General = 1,
        Spinal = 2,
        Epidural = 3,
        RegionalBlock = 4,
        Local = 5,
        MAC = 6, // Monitored Anesthesia Care
        Sedation = 7
    }

    public enum PacuDestination
    {
        Ward = 1,
        ICU = 2,
        DaySurgeryDischarge = 3,
        Home = 4
    }

    public enum SurgicalConsumableCategory
    {
        Implant = 1,
        Suture = 2,
        Mesh = 3,
        Hemostatic = 4,
        Instrument = 5,
        Other = 6
    }
}
