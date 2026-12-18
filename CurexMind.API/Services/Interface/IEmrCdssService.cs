using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.EMR;

namespace CurexMind.API.Services.Interface
{
    public interface IEmrCdssService
    {
        // TASK-091: Longitudinal Patient Health Record (LPHR) Timeline Aggregator
        Task<Result<LongitudinalPatientTimelineResponse>> GetLongitudinalTimelineAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-092: Clinical Decision Support System (CDSS) Rule Engine
        Task<Result<IReadOnlyList<PatientCdssAlertResponse>>> EvaluateCdssRulesAsync(Guid patientId, EvaluateCdssRulesRequest request, CancellationToken cancellationToken = default);
        Task<Result<PatientCdssAlertResponse>> AcknowledgeCdssAlertAsync(Guid alertId, AcknowledgeCdssAlertRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PatientCdssAlertResponse>>> GetPendingAlertsForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-093 & TASK-094: Clinical Problem List & Chronic Conditions
        Task<Result<ClinicalProblemResponse>> AddProblemAsync(Guid patientId, CreateClinicalProblemRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ClinicalProblemResponse>>> GetProblemsForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<ClinicalProblemResponse>> ResolveProblemAsync(Guid problemId, ResolveClinicalProblemRequest request, CancellationToken cancellationToken = default);

        // TASK-095: Chronic Care Management (CCM) Plans
        Task<Result<ChronicCarePlanResponse>> CreateCarePlanAsync(Guid patientId, CreateChronicCarePlanRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ChronicCarePlanResponse>>> GetCarePlansForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-096: Standardized Clinical Handover Summary (SBAR Format)
        Task<Result<ClinicalHandoverSbarResponse>> CreateSbarHandoverAsync(Guid patientId, string reportingUserId, CreateSbarHandoverRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ClinicalHandoverSbarResponse>>> GetSbarHandoversForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-097: Standardized Printable Longitudinal Medical Record Export
        Task<Result<LongitudinalRecordPrintResponse>> GenerateLongitudinalRecordPrintAsync(Guid patientId, CancellationToken cancellationToken = default);

        // Real-Time Drug-Drug Interaction & Allergy Screening
        Task<Result<RealTimeMedicationScreeningResponse>> ScreenCandidateMedicationsAsync(Guid patientId, ScreenCandidateMedicationsRequest request, CancellationToken cancellationToken = default);
    }
}
