using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Clinic.Requests;
using CurexMind.API.Contracts.Clinic.Respones;
using CurexMind.API.Extentions;
using CurexMind.API.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CurexMind.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController(
        IClinicService clinicService,
        IValidator<CreateClinicRequest> createValidator,
        IValidator<UpdateClinicRequest> updateValidator) : ControllerBase
    {
        private readonly IClinicService _clinicService = clinicService;
        private readonly IValidator<CreateClinicRequest> _createValidator = createValidator;
        private readonly IValidator<UpdateClinicRequest> _updateValidator = updateValidator;

        [HttpGet]
        [Authorize]
        [HasPermission(Permissions.Clinics.View)]
        [ProducesResponseType(typeof(PagedClinicResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _clinicService.GetAllAsync(search, isActive, page, pageSize, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Clinics.View)]
        [ProducesResponseType(typeof(ClinicDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _clinicService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost]
        [Authorize]
        [HasPermission(Permissions.Clinics.Manage)]
        [ProducesResponseType(typeof(ClinicDetailsResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateClinicRequest request,
            CancellationToken cancellationToken = default)
        {
            var validation = await _createValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _clinicService.CreateAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Clinics.Manage)]
        [ProducesResponseType(typeof(ClinicDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateClinicRequest request,
            CancellationToken cancellationToken = default)
        {
            var validation = await _updateValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _clinicService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        [HasPermission(Permissions.Clinics.Manage)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _clinicService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
