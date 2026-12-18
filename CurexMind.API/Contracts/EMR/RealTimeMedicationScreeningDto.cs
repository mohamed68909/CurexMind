namespace CurexMind.API.Contracts.EMR
{
    public record ScreenCandidateMedicationsRequest(
        IReadOnlyList<string> CandidateMedications,
        bool IncludeActivePrescriptions = true
    );

    public record RealTimeMedicationScreeningResponse(
        Guid PatientId,
        string PatientName,
        int KnownAllergiesCount,
        int ActiveMedicationsCount,
        bool HasContraindications,
        bool HasMajorInteractions,
        bool HasAllergyAlerts,
        IReadOnlyList<DrugInteractionAlertItem> DrugInteractions,
        IReadOnlyList<AllergyCrossReactionAlertItem> AllergyAlerts
    );

    public record DrugInteractionAlertItem(
        string DrugA,
        string DrugB,
        string Severity, // "Contraindicated", "Major", "Moderate", "Minor"
        string Mechanism,
        string ClinicalRecommendation
    );

    public record AllergyCrossReactionAlertItem(
        string Allergen,
        string PrescribedMedication,
        string ReactionRisk,
        string Severity, // "High Risk", "Moderate-High Risk"
        string ClinicalRecommendation
    );
}
