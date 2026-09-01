using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.ClinicalTrials;

namespace CurexMind.API.Services.Interface
{
    public interface IClinicalTrialsAndBiobankService
    {
        // TASK-129 & TASK-130: Protocols & Study Arms
        Task<Result<ProtocolResponse>> CreateProtocolAsync(CreateProtocolRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ProtocolResponse>>> GetAllProtocolsAsync(CancellationToken cancellationToken = default);
        Task<Result<ProtocolResponse>> GetProtocolByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<StudyArmResponse>> AddStudyArmAsync(Guid protocolId, AddStudyArmRequest request, CancellationToken cancellationToken = default);

        // TASK-131 & TASK-132: Subject Enrollment, e-Consent & Randomization
        Task<Result<SubjectEnrollmentResponse>> EnrollSubjectAsync(EnrollSubjectRequest request, CancellationToken cancellationToken = default);
        Task<Result<SubjectEnrollmentResponse>> RandomizeSubjectAsync(Guid subjectId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<SubjectEnrollmentResponse>>> GetSubjectsForProtocolAsync(Guid protocolId, CancellationToken cancellationToken = default);

        // TASK-133 & TASK-134: Adverse Events (AE/SAE) & Expedited Safety Reporting
        Task<Result<AdverseEventResponse>> ReportAdverseEventAsync(ReportAdverseEventRequest request, string staffUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<AdverseEventResponse>>> GetAdverseEventsForProtocolAsync(Guid protocolId, CancellationToken cancellationToken = default);

        // TASK-135 & TASK-136: Biobanking Specimen Registry & Chain-of-Custody Checkout
        Task<Result<BioSpecimenResponse>> RegisterBioSpecimenAsync(RegisterBioSpecimenRequest request, CancellationToken cancellationToken = default);
        Task<Result<BioSpecimenResponse>> GetBioSpecimenByBarcodeAsync(string barcode, CancellationToken cancellationToken = default);
        Task<Result<BioSpecimenResponse>> CheckoutBioSpecimenAsync(Guid specimenId, CheckoutBioSpecimenRequest request, string userId, CancellationToken cancellationToken = default);
    }
}
