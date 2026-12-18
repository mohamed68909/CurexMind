using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CurexMind.API.Controllers
{
    [Route("api/doctor-workbench")]
    [ApiController]
    public class DoctorWorkbenchController : ControllerBase
    {
        private readonly IPatientQueueService _queueService;
        private readonly IClinicalOrderSetService _orderSetService;
        private readonly IValidator<CheckInPatientQueueRequest> _checkInValidator;

        public DoctorWorkbenchController(
            IPatientQueueService queueService,
            IClinicalOrderSetService orderSetService,
            IValidator<CheckInPatientQueueRequest> checkInValidator)
        {
            _queueService = queueService;
            _orderSetService = orderSetService;
            _checkInValidator = checkInValidator;
        }

        [HttpPost("queue/check-in")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.Manage)]
        [ProducesResponseType(typeof(PatientQueueResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CheckIn([FromBody] CheckInPatientQueueRequest request, CancellationToken cancellationToken)
        {
            var validation = await _checkInValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _queueService.CheckInPatientAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("queue/{queueId:guid}/call")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.Manage)]
        [ProducesResponseType(typeof(PatientQueueResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CallPatient(Guid queueId, CancellationToken cancellationToken)
        {
            var result = await _queueService.CallPatientAsync(queueId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("queue/{queueId:guid}/start")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.Manage)]
        [ProducesResponseType(typeof(PatientQueueResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> StartConsultation(Guid queueId, CancellationToken cancellationToken)
        {
            var result = await _queueService.StartConsultationAsync(queueId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("queue/{queueId:guid}/complete")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.Manage)]
        [ProducesResponseType(typeof(PatientQueueResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CompleteConsultation(Guid queueId, CancellationToken cancellationToken)
        {
            var result = await _queueService.CompleteConsultationAsync(queueId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("queue/{queueId:guid}/no-show")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.Manage)]
        [ProducesResponseType(typeof(PatientQueueResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkNoShow(Guid queueId, CancellationToken cancellationToken)
        {
            var result = await _queueService.MarkNoShowAsync(queueId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("doctors/{doctorId:guid}/daily-queue")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.View)]
        [ProducesResponseType(typeof(DoctorQueueSummaryResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorDailyQueue(Guid doctorId, [FromQuery] DateTime? date, CancellationToken cancellationToken)
        {
            var result = await _queueService.GetDoctorDailyQueueAsync(doctorId, date, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("clinics/{clinicId:guid}/daily-queue")]
        [Authorize]
        [HasPermission(Permissions.DoctorQueue.View)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientQueueResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetClinicDailyQueue(Guid clinicId, [FromQuery] DateTime? date, CancellationToken cancellationToken)
        {
            var result = await _queueService.GetClinicDailyQueueAsync(clinicId, date, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #region 1-Click Clinical Order Sets & Protocols

        [HttpGet("order-sets")]
        [HasPermission(Permissions.Encounters.View)]
        [ProducesResponseType(typeof(IReadOnlyList<ClinicalOrderSetResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrderSets([FromQuery] string? specialty, [FromQuery] Guid? doctorId, CancellationToken cancellationToken)
        {
            var result = await _orderSetService.GetOrderSetsAsync(specialty, doctorId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("order-sets/{id:guid}")]
        [HasPermission(Permissions.Encounters.View)]
        [ProducesResponseType(typeof(ClinicalOrderSetResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrderSetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _orderSetService.GetOrderSetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("order-sets")]
        [HasPermission(Permissions.Prescriptions.Create)]
        [ProducesResponseType(typeof(ClinicalOrderSetResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateOrderSet([FromBody] CreateClinicalOrderSetRequest request, CancellationToken cancellationToken)
        {
            var result = await _orderSetService.CreateOrderSetAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPost("encounters/{encounterId:guid}/apply-order-set/{orderSetId:guid}")]
        [HasPermission(Permissions.Prescriptions.Create)]
        [ProducesResponseType(typeof(ApplyOrderSetResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ApplyOrderSetToEncounter(Guid encounterId, Guid orderSetId, CancellationToken cancellationToken)
        {
            var result = await _orderSetService.ApplyOrderSetToEncounterAsync(encounterId, orderSetId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
