using CurexMind.API.Abstractions;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Invoice.Requests;
using CurexMind.API.Contracts.Invoice.Responses;
using CurexMind.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurexMind.API.Controllers
{
    [Route("api/invoices")]
    [ApiController]
    [Authorize]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        
        [HttpGet]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Accountant.Name}")]
        [ProducesResponseType(typeof(IEnumerable<InvoiceSummaryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllInvoices()
        {
            var result = await _invoiceService.GetAllInvoicesAsync();
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("service-types")]
        [Authorize]
        [ProducesResponseType(typeof(IEnumerable<ServiceTypeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServiceTypes(CancellationToken cancel)
        {
            var result = await _invoiceService.GetServiceTypesAsync(cancel);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("patient/{patientId:guid}")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Accountant.Name},{DefaultRoles.Patient.Name}")]
        [ProducesResponseType(typeof(IEnumerable<InvoiceSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatientInvoices(Guid patientId, CancellationToken cancel)
        {
            var isAuthorizedStaff =
                User.IsAdmin() ||
                User.IsInRole(DefaultRoles.Manager.Name) ||
                User.IsInRole(DefaultRoles.Receptionist.Name) ||
                User.IsInRole(DefaultRoles.Doctor.Name) ||
                User.IsInRole(DefaultRoles.Accountant.Name);

            if (!isAuthorizedStaff && User.GetPatientId() != patientId)
                return Forbid();

            var result = await _invoiceService.GetInvoicesByPatientIdAsync(patientId, cancel);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

       
        [HttpGet("{invoiceId:guid}")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Accountant.Name},{DefaultRoles.Patient.Name}")]
        [ProducesResponseType(typeof(InvoiceDetailsDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceDetails(Guid invoiceId)
        {
            var isAuthorizedStaff =
                User.IsAdmin() ||
                User.IsInRole(DefaultRoles.Manager.Name) ||
                User.IsInRole(DefaultRoles.Receptionist.Name) ||
                User.IsInRole(DefaultRoles.Accountant.Name);

            Guid? callerPatientId = null;
            if (!isAuthorizedStaff)
            {
                callerPatientId = User.GetPatientId();
                if (!callerPatientId.HasValue)
                    return Forbid();
            }

            var result = await _invoiceService.GetInvoiceDetailsAsync(invoiceId);
            if (!result.IsSuccess) return result.ToProblem();

            if (!isAuthorizedStaff && callerPatientId != result.Value.Patient.Id)
                return Forbid();

            return Ok(result.Value);
        }

       
        [HttpPost]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Accountant.Name}")]
        [ProducesResponseType(typeof(InvoiceDetailsDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceDto request, CancellationToken cancel)
        {
            var result = await _invoiceService.CreateInvoiceAsync(request, cancel);

            return result.IsSuccess
                ? CreatedAtAction(nameof(GetInvoiceDetails), new { invoiceId = result.Value.InvoiceId }, result.Value)
                : result.ToProblem();
        }

        
        [HttpPut("{invoiceId:guid}")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Accountant.Name}")]
        public async Task<IActionResult> UpdateInvoice(Guid invoiceId, [FromBody] UpdateInvoiceDto request, CancellationToken cancel)
        {
            var result = await _invoiceService.UpdateInvoiceAsync(invoiceId, request, cancel);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

       
        [HttpDelete("{invoiceId:guid}")]
        [Authorize(Roles = DefaultRoles.Admin.Name)]
        public async Task<IActionResult> DeleteInvoice(Guid invoiceId)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(invoiceId);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

    
        [HttpGet("{invoiceId:guid}/pdf")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Accountant.Name},{DefaultRoles.Patient.Name}")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> GeneratePdf(Guid invoiceId, CancellationToken cancel)
        {
            var isAuthorizedStaff =
                User.IsAdmin() ||
                User.IsInRole(DefaultRoles.Manager.Name) ||
                User.IsInRole(DefaultRoles.Receptionist.Name) ||
                User.IsInRole(DefaultRoles.Accountant.Name);

            Guid? patientId = null;
            if (!isAuthorizedStaff)
            {
                patientId = User.GetPatientId();
                if (!patientId.HasValue)
                    return Forbid();
            }

            var result = await _invoiceService.GeneratePdfExportAsync(
                invoiceId,
                patientId: patientId,
                enforceOwnership: !isAuthorizedStaff,
                cancellationToken: cancel);
            if (!result.IsSuccess) return result.ToProblem();

            return File(result.Value, "application/pdf", $"Invoice_{invoiceId}.pdf");
        }
    }
}