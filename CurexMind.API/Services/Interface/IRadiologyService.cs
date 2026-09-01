using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Radiology;

namespace CurexMind.API.Services.Interface
{
    public interface IRadiologyService
    {
        // TASK-063 & TASK-064: Modality Worklist & Study Scheduling
        Task<Result<RadiologyStudyResponse>> ScheduleStudyAsync(ScheduleRadiologyStudyRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<RadiologyStudyResponse>>> GetModalityWorklistAsync(ModalityWorklistFilterRequest filter, CancellationToken cancellationToken = default);
        Task<Result<RadiologyStudyResponse>> GetStudyByIdAsync(Guid studyId, CancellationToken cancellationToken = default);

        // TASK-065: Radiographer Acquisition & DICOM Viewer URL
        Task<Result<RadiologyStudyResponse>> AcquireStudyAsync(Guid studyId, string radiographerUserId, AcquireStudyRequest request, CancellationToken cancellationToken = default);

        // TASK-066: Radiologist Structured Reporting & RADS Classification
        Task<Result<RadiologyReportResponse>> CreateReportAsync(Guid studyId, string radiologistUserId, CreateRadiologyReportRequest request, CancellationToken cancellationToken = default);
        Task<Result<RadiologyReportResponse>> GetReportAsync(Guid studyId, CancellationToken cancellationToken = default);

        // TASK-067: Radiologist Addendum Workflow
        Task<Result<RadiologyReportAddendumResponse>> AddReportAddendumAsync(Guid reportId, string radiologistUserId, AddRadiologyAddendumRequest request, CancellationToken cancellationToken = default);

        // TASK-068: Critical Imaging Urgent Alerting & Acknowledgement
        Task<Result<RadiologyCriticalAlertResponse>> AcknowledgeCriticalAlertAsync(Guid studyId, string doctorUserId, AcknowledgeCriticalImagingAlertRequest request, CancellationToken cancellationToken = default);
        Task<Result<RadiologyCriticalAlertResponse>> GetCriticalAlertAsync(Guid studyId, CancellationToken cancellationToken = default);

        // TASK-069: Standardized Printable Radiology Report
        Task<Result<RadiologyReportPrintResponse>> GeneratePrintableReportAsync(Guid studyId, CancellationToken cancellationToken = default);
    }
}
