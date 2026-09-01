using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class PharmacyErrors
    {
        public static readonly Error MedicationNotFound =
            new("Pharmacy.MedicationNotFound", "The specified medication was not found in the pharmacy catalog.");

        public static readonly Error BatchNotFound =
            new("Pharmacy.BatchNotFound", "The specified inventory batch was not found.");

        public static readonly Error InsufficientStock =
            new("Pharmacy.InsufficientStock", "Insufficient stock available in the pharmacy inventory to dispense this quantity.");

        public static readonly Error PrescriptionNotFound =
            new("Pharmacy.PrescriptionNotFound", "The requested prescription was not found.");

        public static readonly Error PrescriptionAlreadyDispensed =
            new("Pharmacy.PrescriptionAlreadyDispensed", "The requested prescription has already been dispensed.");

        public static readonly Error ControlledSubstanceWitnessRequired =
            new("Pharmacy.ControlledSubstanceWitnessRequired", "Controlled substances and narcotics require a double-check witness staff signature.");

        public static readonly Error PatientAllergyContraindicated =
            new("Pharmacy.PatientAllergyContraindicated", "The patient has a documented severe allergy to this medication or drug class.");

        public static readonly Error DispenseOrderNotFound =
            new("Pharmacy.DispenseOrderNotFound", "The specified pharmacy dispense order was not found.");
    }
}
