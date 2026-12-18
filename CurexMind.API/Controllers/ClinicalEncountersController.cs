using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CurexMind.API.Controllers
{
    [Route("api/clinical-encounters")]
    [ApiController]
    public class ClinicalEncountersController : ControllerBase
    {
        private readonly IClinicalEncounterService _encounterService;
        private readonly IMedicalPdfReportGenerator _pdfGenerator;
        private readonly IValidator<CreateClinicalEncounterRequest> _createEncounterValidator;
        private readonly IValidator<UpdateClinicalEncounterRequest> _updateEncounterValidator;
        private readonly IValidator<CreateEncounterAddendumRequest> _addendumValidator;
        private readonly IValidator<CreatePrescriptionRequest> _prescriptionValidator;
        private readonly IValidator<CreateDiagnosticOrderRequest> _diagnosticOrderValidator;

        public ClinicalEncountersController(
            IClinicalEncounterService encounterService,
            IMedicalPdfReportGenerator pdfGenerator,
            IValidator<CreateClinicalEncounterRequest> createEncounterValidator,
            IValidator<UpdateClinicalEncounterRequest> updateEncounterValidator,
            IValidator<CreateEncounterAddendumRequest> addendumValidator,
            IValidator<CreatePrescriptionRequest> prescriptionValidator,
            IValidator<CreateDiagnosticOrderRequest> diagnosticOrderValidator)
        {
            _encounterService = encounterService;
            _pdfGenerator = pdfGenerator;
            _createEncounterValidator = createEncounterValidator;
            _updateEncounterValidator = updateEncounterValidator;
            _addendumValidator = addendumValidator;
            _prescriptionValidator = prescriptionValidator;
            _diagnosticOrderValidator = diagnosticOrderValidator;
        }

        #region Encounters CRUD & Sign-Off

        [HttpPost]
        [Authorize]
        [HasPermission(Permissions.Encounters.Create)]
        [ProducesResponseType(typeof(ClinicalEncounterResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEncounter([FromBody] CreateClinicalEncounterRequest request, CancellationToken cancellationToken)
        {
            var validation = await _createEncounterValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _encounterService.CreateEncounterAsync(request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetEncounterById), new { id = result.Value.Id }, result.Value) : result.ToProblem();
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Encounters.View)]
        [ProducesResponseType(typeof(ClinicalEncounterResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEncounterById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _encounterService.GetEncounterByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Encounters.Update)]
        [ProducesResponseType(typeof(ClinicalEncounterResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateEncounter(Guid id, [FromBody] UpdateClinicalEncounterRequest request, CancellationToken cancellationToken)
        {
            var validation = await _updateEncounterValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _encounterService.UpdateEncounterAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{id:guid}/sign-off")]
        [Authorize]
        [HasPermission(Permissions.Encounters.SignOff)]
        [ProducesResponseType(typeof(ClinicalEncounterResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SignOffEncounter(Guid id, [FromBody] SignOffEncounterRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _encounterService.SignOffEncounterAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{id:guid}/addendums")]
        [Authorize]
        [HasPermission(Permissions.Encounters.Addendum)]
        [ProducesResponseType(typeof(EncounterAddendumResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAddendum(Guid id, [FromBody] CreateEncounterAddendumRequest request, CancellationToken cancellationToken)
        {
            var validation = await _addendumValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var result = await _encounterService.AddAddendumAsync(id, userId, request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("{id:guid}/pdf")]
        [Authorize]
        [HasPermission(Permissions.Encounters.View)]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEncounterMedicalReportPdf(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pdfGenerator.GenerateEncounterMedicalReportPdfAsync(id, cancellationToken);
            if (!result.IsSuccess) return result.ToProblem();

            return File(result.Value, "application/pdf", $"Medical_Report_{id:N}.pdf");
        }

        #endregion

        #region E-Prescriptions

        [HttpGet("/api/prescriptions/{id:guid}/pdf")]
        [Authorize]
        [HasPermission(Permissions.Prescriptions.View)]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPrescriptionPdf(Guid id, CancellationToken cancellationToken)
        {
            var result = await _pdfGenerator.GeneratePrescriptionPdfAsync(id, cancellationToken);
            if (!result.IsSuccess) return result.ToProblem();

            return File(result.Value, "application/pdf", $"Rx_Prescription_{id:N}.pdf");
        }

        [HttpPost("/api/prescriptions")]
        [Authorize]
        [HasPermission(Permissions.Prescriptions.Create)]
        [ProducesResponseType(typeof(PrescriptionResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePrescription([FromBody] CreatePrescriptionRequest request, CancellationToken cancellationToken)
        {
            var validation = await _prescriptionValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _encounterService.CreatePrescriptionAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("/api/prescriptions/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Prescriptions.View)]
        [ProducesResponseType(typeof(PrescriptionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPrescriptionById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _encounterService.GetPrescriptionByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("/api/patients/{patientId:guid}/prescriptions")]
        [Authorize]
        [HasPermission(Permissions.Prescriptions.View)]
        [ProducesResponseType(typeof(IReadOnlyList<PrescriptionResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPrescriptionsByPatient(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _encounterService.GetPrescriptionsByPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Diagnostic Orders

        [HttpPost("/api/diagnostic-orders")]
        [Authorize]
        [HasPermission(Permissions.DiagnosticOrders.Create)]
        [ProducesResponseType(typeof(DiagnosticOrderResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateDiagnosticOrder([FromBody] CreateDiagnosticOrderRequest request, CancellationToken cancellationToken)
        {
            var validation = await _diagnosticOrderValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _encounterService.CreateDiagnosticOrderAsync(request, cancellationToken);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
        }

        [HttpGet("/api/diagnostic-orders/{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.DiagnosticOrders.View)]
        [ProducesResponseType(typeof(DiagnosticOrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDiagnosticOrderById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _encounterService.GetDiagnosticOrderByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("/api/diagnostic-orders/{orderId:guid}/items/{itemId:guid}")]
        [Authorize]
        [HasPermission(Permissions.DiagnosticOrders.Update)]
        [ProducesResponseType(typeof(DiagnosticOrderItemResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDiagnosticOrderItem(Guid orderId, Guid itemId, [FromBody] UpdateDiagnosticOrderItemRequest request, CancellationToken cancellationToken)
        {
            var result = await _encounterService.UpdateDiagnosticOrderItemAsync(orderId, itemId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("/api/patients/{patientId:guid}/diagnostic-orders")]
        [Authorize]
        [HasPermission(Permissions.DiagnosticOrders.View)]
        [ProducesResponseType(typeof(IReadOnlyList<DiagnosticOrderResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDiagnosticOrdersByPatient(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _encounterService.GetDiagnosticOrdersByPatientAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion

        #region Patient Medical Timeline

        [HttpGet("/api/patients/{patientId:guid}/encounters/timeline")]
        [Authorize]
        [HasPermission(Permissions.Encounters.View)]
        [ProducesResponseType(typeof(IReadOnlyList<EncounterTimelineItemResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientTimeline(Guid patientId, CancellationToken cancellationToken)
        {
            var result = await _encounterService.GetPatientTimelineAsync(patientId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        #endregion
    }
}
