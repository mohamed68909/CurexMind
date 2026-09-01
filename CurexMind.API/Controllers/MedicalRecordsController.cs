using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/medical-records")]
    [ApiController]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordsService _medicalRecordsService;
        private readonly IValidator<CreatePatientRiskAlertRequest> _createAlertValidator;
        private readonly IValidator<ResolvePatientRiskAlertRequest> _resolveAlertValidator;

        public MedicalRecordsController(
            IMedicalRecordsService medicalRecordsService,
            IValidator<CreatePatientRiskAlertRequest> createAlertValidator,
            IValidator<ResolvePatientRiskAlertRequest> resolveAlertValidator)
        {
            _medicalRecordsService = medicalRecordsService;
            _createAlertValidator = createAlertValidator;
            _resolveAlertValidator = resolveAlertValidator;
        }

        [HttpGet("patients/{patientId:guid}/unified-ehr")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.View)]
        [ProducesResponseType(typeof(UnifiedEhrResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUnifiedEhr(Guid patientId, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var result = await _medicalRecordsService.GetUnifiedEhrAsync(patientId, userId, ip, userAgent, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/diagnoses")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.View)]
        [ProducesResponseType(typeof(IReadOnlyList<Icd10DiagnosisHistoryItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetIcd10DiagnosisHistory(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _medicalRecordsService.GetIcd10DiagnosisHistoryAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/vitals/analytics")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.View)]
        [ProducesResponseType(typeof(VitalSignsAnalyticsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetVitalSignsAnalytics(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _medicalRecordsService.GetVitalSignsAnalyticsAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/export")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.Export)]
        [ProducesResponseType(typeof(MedicalRecordExportResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExportMedicalRecord(Guid patientId, [FromQuery] string format = "JSON", CancellationToken cancellationToken = default)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var result = await _medicalRecordsService.ExportMedicalRecordAsync(patientId, userId, format, ip, userAgent, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/audit-logs")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.AuditLogs)]
        [ProducesResponseType(typeof(IReadOnlyList<MedicalRecordAuditLogResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAccessAuditLogs(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _medicalRecordsService.GetAccessAuditLogsAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patients/{patientId:guid}/risk-alerts")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.View)]
        [ProducesResponseType(typeof(IReadOnlyList<PatientRiskAlertResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRiskAlerts(Guid patientId, [FromQuery] bool activeOnly = true, CancellationToken cancellationToken = default)
        {
            var result = await _medicalRecordsService.GetPatientRiskAlertsAsync(patientId, activeOnly, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("patients/{patientId:guid}/risk-alerts")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.RiskAlerts)]
        [ProducesResponseType(typeof(PatientRiskAlertResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateRiskAlert(Guid patientId, [FromBody] CreatePatientRiskAlertRequest request, CancellationToken cancellationToken)
        {
            var validation = await _createAlertValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _medicalRecordsService.CreatePatientRiskAlertAsync(patientId, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpPut("risk-alerts/{alertId:guid}/resolve")]
        [Authorize]
        [HasPermission(Permissions.MedicalRecords.RiskAlerts)]
        [ProducesResponseType(typeof(PatientRiskAlertResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResolveRiskAlert(Guid alertId, [FromBody] ResolvePatientRiskAlertRequest request, CancellationToken cancellationToken)
        {
            var validation = await _resolveAlertValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _medicalRecordsService.ResolvePatientRiskAlertAsync(alertId, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
