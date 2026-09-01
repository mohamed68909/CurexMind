using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Laboratory;

namespace CurexMind.API.Services.Interface
{
    public interface ILaboratoryService
    {
        // TASK-056 & TASK-057: Specimen Accessioning, Collection, Reception & Worklists
        Task<Result<LabSpecimenResponse>> CollectSpecimenAsync(string staffUserId, CollectSpecimenRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabSpecimenResponse>> ReceiveSpecimenInLabAsync(Guid specimenId, string staffUserId, CancellationToken cancellationToken = default);
        Task<Result<LabSpecimenResponse>> RejectSpecimenAsync(Guid specimenId, string staffUserId, RejectSpecimenRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<LabSpecimenResponse>>> GetWorklistAsync(LabWorklistFilterRequest filter, CancellationToken cancellationToken = default);
        Task<Result<LabSpecimenResponse>> GetSpecimenByIdAsync(Guid specimenId, CancellationToken cancellationToken = default);

        // TASK-058 & TASK-059: Multi-Parameter Result Entry, Flagging, & Delta Checks
        Task<Result<IReadOnlyList<LabTestParameterResultResponse>>> EnterResultsAsync(Guid specimenId, string techUserId, BatchEnterLabResultsRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<LabTestParameterResultResponse>>> GetSpecimenResultsAsync(Guid specimenId, CancellationToken cancellationToken = default);

        // TASK-060 & TASK-061: Pathologist Verification & Panic Value Alerting
        Task<Result<LabVerificationResponse>> VerifyReportAsync(Guid specimenId, string pathologistUserId, VerifyLabReportRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabVerificationResponse>> AcknowledgePanicAlertAsync(Guid specimenId, string doctorUserId, AcknowledgePanicAlertRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabVerificationResponse>> GetVerificationReportAsync(Guid specimenId, CancellationToken cancellationToken = default);

        // TASK-062: Standardized Printable Lab Report
        Task<Result<LabReportPrintResponse>> GeneratePrintableReportAsync(Guid specimenId, CancellationToken cancellationToken = default);
    }
}
