using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.EMPI;

namespace CurexMind.API.Services.Interface
{
    public interface IEmpiAndPortalService
    {
        // TASK-121 & TASK-122: Enterprise Master Patient Index (EMPI) & Record Merging
        Task<Result<IReadOnlyList<PotentialDuplicateResponse>>> ScanAndGetPotentialDuplicatesAsync(CancellationToken cancellationToken = default);
        Task<Result<MergePatientResponse>> MergePatientRecordsAsync(MergePatientRequest request, string staffUserId, CancellationToken cancellationToken = default);
        Task<Result<bool>> UnmergePatientRecordsAsync(Guid mergeAuditId, string staffUserId, CancellationToken cancellationToken = default);

        // TASK-126: Family Member / Dependent Proxy Access
        Task<Result<ProxyAccessResponse>> GrantProxyAccessAsync(GrantProxyAccessRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ProxyAccessResponse>>> GetProxyAccessForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<bool>> RevokeProxyAccessAsync(Guid proxyAccessId, CancellationToken cancellationToken = default);

        // TASK-127 & TASK-128: Patient Portal Secure Messaging
        Task<Result<PortalMessageResponse>> SendPortalMessageAsync(SendPortalMessageRequest request, string senderUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PortalMessageResponse>>> GetPortalMessagesAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<PortalMessageResponse>> MarkMessageAsReadAsync(Guid messageId, CancellationToken cancellationToken = default);
    }
}
