using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.EMPI;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class EmpiAndPortalController : ControllerBase
    {
        private readonly IEmpiAndPortalService _empiService;
        private readonly IValidator<MergePatientRequest> _mergeValidator;
        private readonly IValidator<GrantProxyAccessRequest> _proxyValidator;
        private readonly IValidator<SendPortalMessageRequest> _messageValidator;

        public EmpiAndPortalController(
            IEmpiAndPortalService empiService,
            IValidator<MergePatientRequest> mergeValidator,
            IValidator<GrantProxyAccessRequest> proxyValidator,
            IValidator<SendPortalMessageRequest> messageValidator)
        {
            _empiService = empiService;
            _mergeValidator = mergeValidator;
            _proxyValidator = proxyValidator;
            _messageValidator = messageValidator;
        }

        #region EMPI Deduplication & Record Merging

        [HttpGet("empi/duplicates")]
        [Authorize]
        [HasPermission(Permissions.Empi.ManageDuplicates)]
        [ProducesResponseType(typeof(IReadOnlyList<PotentialDuplicateResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPotentialDuplicates(CancellationToken cancellationToken)
        {
            var result = await _empiService.ScanAndGetPotentialDuplicatesAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("empi/merge")]
        [Authorize]
        [HasPermission(Permissions.Empi.MergePatient)]
        [ProducesResponseType(typeof(MergePatientResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> MergePatients([FromBody] MergePatientRequest request, CancellationToken cancellationToken)
        {
            var validation = await _mergeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _empiService.MergePatientRecordsAsync(request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("empi/unmerge/{mergeAuditId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Empi.UnmergePatient)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<IActionResult> UnmergePatients(Guid mergeAuditId, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _empiService.UnmergePatientRecordsAsync(mergeAuditId, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Patient Proxy Access & Family Delegation

        [HttpPost("portal/proxy/grant")]
        [Authorize]
        [HasPermission(Permissions.Portal.ManageProxy)]
        [ProducesResponseType(typeof(ProxyAccessResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> GrantProxyAccess([FromBody] GrantProxyAccessRequest request, CancellationToken cancellationToken)
        {
            var validation = await _proxyValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _empiService.GrantProxyAccessAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("portal/proxy/patient/{patientId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Portal.View)]
        [ProducesResponseType(typeof(IReadOnlyList<ProxyAccessResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProxyAccesses(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _empiService.GetProxyAccessForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("portal/proxy/{id:guid}/revoke")]
        [Authorize]
        [HasPermission(Permissions.Portal.ManageProxy)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<IActionResult> RevokeProxyAccess(Guid id, CancellationToken cancellationToken)
        {
            var result = await _empiService.RevokeProxyAccessAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Patient Portal Secure Messaging

        [HttpPost("portal/messages")]
        [Authorize]
        [HasPermission(Permissions.Portal.SendMessages)]
        [ProducesResponseType(typeof(PortalMessageResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> SendPortalMessage([FromBody] SendPortalMessageRequest request, CancellationToken cancellationToken)
        {
            var validation = await _messageValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _empiService.SendPortalMessageAsync(request, userId, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("portal/messages/patient/{patientId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Portal.View)]
        [ProducesResponseType(typeof(IReadOnlyList<PortalMessageResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPortalMessages(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _empiService.GetPortalMessagesAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("portal/messages/{id:guid}/read")]
        [Authorize]
        [HasPermission(Permissions.Portal.View)]
        [ProducesResponseType(typeof(PortalMessageResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkMessageAsRead(Guid id, CancellationToken cancellationToken)
        {
            var result = await _empiService.MarkMessageAsReadAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
