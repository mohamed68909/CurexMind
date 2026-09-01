using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Pharmacy
{
    public record CheckInteractionsRequest(
        Guid PrescriptionId
    );

    public record DrugInteractionWarningDto(
        string DrugA,
        string DrugB,
        DdiSeverity Severity,
        string ClinicalDescription,
        string RecommendedAction
    );

    public record AllergyWarningDto(
        string Allergen,
        string PrescribedDrug,
        string ReactionType,
        string Severity
    );

    public record InteractionCheckResponse(
        Guid PrescriptionId,
        bool HasContraindications,
        bool HasMajorInteractions,
        bool HasAllergyAlerts,
        IReadOnlyList<DrugInteractionWarningDto> Interactions,
        IReadOnlyList<AllergyWarningDto> AllergyAlerts
    );

    public record DispenseItemRequest(
        Guid? PrescriptionItemId,
        Guid MedicationCatalogItemId,
        int QuantityToDispense,
        string? InstructionsArabic,
        string? InstructionsEnglish
    );

    public record DispensePrescriptionRequest(
        string? WitnessUserId, // Mandatory for Schedule II/III Controlled substances
        string? DispenseNotes,
        IReadOnlyList<DispenseItemRequest> Items
    );

    public record PrescriptionDispenseItemResponse(
        Guid Id,
        Guid MedicationCatalogItemId,
        string TradeName,
        string GenericName,
        string Strength,
        string? BatchNumber,
        int QuantityDispensed,
        decimal UnitPriceEGP,
        decimal TotalPriceEGP,
        string? InstructionsArabic,
        string? InstructionsEnglish
    );

    public record PrescriptionDispenseOrderResponse(
        Guid Id,
        Guid PrescriptionId,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        string? PharmacistName,
        string? WitnessName,
        DispenseStatus DispenseStatus,
        decimal TotalCostEGP,
        DateTime? DispensedAt,
        string? DispenseNotes,
        IReadOnlyList<PrescriptionDispenseItemResponse> Items
    );

    public record ControlledSubstanceLogResponse(
        Guid Id,
        Guid PrescriptionId,
        Guid MedicationCatalogItemId,
        string MedicationTradeName,
        string GenericName,
        int QuantityDispensed,
        string OrderingDoctorName,
        string DispensingPharmacistName,
        string WitnessStaffName,
        string PatientName,
        string MedicalRecordNumber,
        DateTime DispensedAt,
        string? Notes
    );

    public record PharmacyDispensingLabelDto(
        string PatientName,
        string MedicalRecordNumber,
        string MedicationTradeName,
        string GenericName,
        string Strength,
        string DosageForm,
        int QuantityDispensed,
        string? BatchNumber,
        DateTime? ExpiryDate,
        string InstructionsArabic,
        string InstructionsEnglish,
        string WarningsArabic,
        string WarningsEnglish,
        DateTime DispensedDate,
        string PharmacistName,
        string PrintableHtmlLabel
    );
}
