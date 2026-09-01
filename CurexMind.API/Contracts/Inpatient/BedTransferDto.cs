using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Inpatient
{
    public record TransferBedRequest(
        Guid TargetBedId,
        string TransferReason
    );

    public record BedTransferResponse(
        Guid Id,
        Guid StayId,
        Guid FromBedId,
        string FromRoomBed,
        Guid ToBedId,
        string ToRoomBed,
        DateTime TransferDate,
        string TransferReason,
        string? TransferredByStaffId,
        string? TransferredByName
    );

    public record UpdateBedHousekeepingRequest(
        BedStatus Status, // e.g. Dirty, InCleaning, Available, Maintenance
        string? Notes
    );

    public record DischargePatientRequest(
        DischargeType DischargeType,
        string FinalDiagnosis,
        string? PrimaryIcd10Code,
        string HospitalCourse,
        string? DischargeMedications,
        string? FollowUpInstructions,
        DischargeClearanceStatus MedicalClearance = DischargeClearanceStatus.Approved,
        DischargeClearanceStatus FinancialClearance = DischargeClearanceStatus.Approved,
        DischargeClearanceStatus NursingClearance = DischargeClearanceStatus.Approved
    );

    public record DischargeSummaryResponse(
        Guid Id,
        Guid StayId,
        DateTime DischargeDate,
        DischargeType DischargeType,
        string FinalDiagnosis,
        string? PrimaryIcd10Code,
        string HospitalCourse,
        string? DischargeMedications,
        string? FollowUpInstructions,
        DischargeClearanceStatus MedicalClearance,
        DischargeClearanceStatus FinancialClearance,
        DischargeClearanceStatus NursingClearance,
        string? DischargedByDoctorId,
        string? DischargedByDoctorName
    );
}
