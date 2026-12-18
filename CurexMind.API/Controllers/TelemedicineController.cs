using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Telemedicine;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/telemedicine")]
    [ApiController]
    public class TelemedicineController : ControllerBase
    {
        private readonly ITelemedicineAndRpmService _telehealthService;
        private readonly IValidator<CreateTelemedicineSessionRequest> _sessionValidator;
        private readonly IValidator<PatientCheckInRequest> _checkInValidator;
        private readonly IValidator<CompleteConsultationRequest> _completeValidator;
        private readonly IValidator<IngestRpmReadingRequest> _rpmValidator;

        public TelemedicineController(
            ITelemedicineAndRpmService telehealthService,
            IValidator<CreateTelemedicineSessionRequest> sessionValidator,
            IValidator<PatientCheckInRequest> checkInValidator,
            IValidator<CompleteConsultationRequest> completeValidator,
            IValidator<IngestRpmReadingRequest> rpmValidator)
        {
            _telehealthService = telehealthService;
            _sessionValidator = sessionValidator;
            _checkInValidator = checkInValidator;
            _completeValidator = completeValidator;
            _rpmValidator = rpmValidator;
        }

        #region Virtual Consultations

        [HttpPost("sessions")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.ScheduleSession)]
        [ProducesResponseType(typeof(TelemedicineSessionResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateSession([FromBody] CreateTelemedicineSessionRequest request, CancellationToken cancellationToken)
        {
            var validation = await _sessionValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _telehealthService.CreateSessionAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("sessions/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.View)]
        [ProducesResponseType(typeof(TelemedicineSessionResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSessionById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _telehealthService.GetSessionByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("sessions/{id:guid}/check-in")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.JoinRoom)]
        [ProducesResponseType(typeof(TelemedicineSessionResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> PatientCheckIn(Guid id, [FromBody] PatientCheckInRequest request, CancellationToken cancellationToken)
        {
            var validation = await _checkInValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _telehealthService.PatientCheckInAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("sessions/{id:guid}/start")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.ScheduleSession)]
        [ProducesResponseType(typeof(TelemedicineSessionResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> StartConsultation(Guid id, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _telehealthService.StartConsultationAsync(id, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("sessions/{id:guid}/complete")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.ScheduleSession)]
        [ProducesResponseType(typeof(TelemedicineSessionResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CompleteConsultation(Guid id, [FromBody] CompleteConsultationRequest request, CancellationToken cancellationToken)
        {
            var validation = await _completeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _telehealthService.CompleteConsultationAsync(id, request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("sessions/doctor/{doctorId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.View)]
        [ProducesResponseType(typeof(IReadOnlyList<TelemedicineSessionResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorSessions(Guid doctorId, CancellationToken cancellationToken)
        {
            var result = await _telehealthService.GetSessionsForDoctorAsync(doctorId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("sessions/patient/{patientId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.View)]
        [ProducesResponseType(typeof(IReadOnlyList<TelemedicineSessionResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientSessions(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _telehealthService.GetSessionsForPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Remote Patient Monitoring (RPM)

        [HttpPost("rpm/readings")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.ManageRpm)]
        [ProducesResponseType(typeof(RpmReadingResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> IngestRpmReading([FromBody] IngestRpmReadingRequest request, CancellationToken cancellationToken)
        {
            var validation = await _rpmValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _telehealthService.IngestRpmReadingAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("rpm/patient/{patientId:guid}")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.View)]
        [ProducesResponseType(typeof(IReadOnlyList<RpmReadingResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientRpmReadings(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _telehealthService.GetPatientRpmReadingsAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("rpm/alerts")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.View)]
        [ProducesResponseType(typeof(IReadOnlyList<RpmReadingResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveRpmAlerts(CancellationToken cancellationToken)
        {
            var result = await _telehealthService.GetActiveRpmAlertsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("rpm/alerts/{id:guid}/acknowledge")]
        [Authorize]
        [HasPermission(Permissions.Telemedicine.AcknowledgeAlerts)]
        [ProducesResponseType(typeof(RpmReadingResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> AcknowledgeRpmAlert(Guid id, [FromBody] AcknowledgeRpmAlertRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _telehealthService.AcknowledgeRpmAlertAsync(id, request, userId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
