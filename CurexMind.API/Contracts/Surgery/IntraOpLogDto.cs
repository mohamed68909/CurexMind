using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Surgery
{
    public record CreateIntraOpLogRequest(
        DateTime IncisionTime,
        DateTime ClosureTime,
        int EstimatedBloodLossMl,
        int UrineOutputMl,
        int FluidsAdministeredMl,
        string SurgicalFindings,
        string? Complications,
        string? ScrubNurseId,
        string? CirculatingNurseId
    );

    public record IntraOpLogResponse(
        Guid Id,
        Guid SurgeryBookingId,
        DateTime IncisionTime,
        DateTime ClosureTime,
        int EstimatedBloodLossMl,
        int UrineOutputMl,
        int FluidsAdministeredMl,
        string SurgicalFindings,
        string? Complications,
        string? ScrubNurseName,
        string? CirculatingNurseName,
        DateTime RecordedAt
    );

    public record CreatePacuRecordRequest(
        int ActivityScore,      // 0 - 2
        int RespirationScore,   // 0 - 2
        int CirculationScore,   // 0 - 2
        int ConsciousnessScore, // 0 - 2
        int O2SaturationScore,  // 0 - 2
        PacuDestination DischargeDestination,
        string? NurseNotes
    );

    public record PacuRecordResponse(
        Guid Id,
        Guid SurgeryBookingId,
        DateTime AdmissionTime,
        DateTime? DischargeTime,
        int ActivityScore,
        int RespirationScore,
        int CirculationScore,
        int ConsciousnessScore,
        int O2SaturationScore,
        int TotalAldreteScore,
        bool IsDischargeCriteriaMet,
        PacuDestination DischargeDestination,
        string? NurseNotes,
        string? PacuNurseName
    );

    public record CreateOperativeReportRequest(
        string PreOpDiagnosis,
        string PostOpDiagnosis,
        string ProcedureDescription,
        string? DvtProphylaxisOrders,
        string? PostOpAnalgesiaOrders,
        string? WoundCareOrders,
        string? DietOrders,
        string? ActivityOrders
    );

    public record OperativeReportResponse(
        Guid Id,
        Guid SurgeryBookingId,
        string PreOpDiagnosis,
        string PostOpDiagnosis,
        string ProcedureDescription,
        string? DvtProphylaxisOrders,
        string? PostOpAnalgesiaOrders,
        string? WoundCareOrders,
        string? DietOrders,
        string? ActivityOrders,
        string? ReportedByDoctorName,
        DateTime ReportedAt
    );

    public record AddSurgicalConsumableRequest(
        string ItemName,
        SurgicalConsumableCategory Category,
        string? LotSerialNumber,
        DateTime? ExpiryDate,
        int QuantityUsed,
        decimal UnitCostEGP,
        bool SterilityVerified = true,
        string? Notes = null
    );

    public record SurgicalConsumableResponse(
        Guid Id,
        Guid SurgeryBookingId,
        string ItemName,
        SurgicalConsumableCategory Category,
        string? LotSerialNumber,
        DateTime? ExpiryDate,
        int QuantityUsed,
        decimal UnitCostEGP,
        decimal TotalCostEGP,
        bool SterilityVerified,
        string? Notes
    );
}
