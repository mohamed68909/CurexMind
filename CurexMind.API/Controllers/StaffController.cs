using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Authentication;
using CurexMind.API.Contracts.Staff.Requests;
using CurexMind.API.Contracts.Staff.Responses;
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
    public class StaffController(
        IStaffService staffService,
        IValidator<CreateStaffRequest> createValidator,
        IValidator<UpdateStaffRequest> updateValidator) : ControllerBase
    {
        private readonly IStaffService _staffService = staffService;
        private readonly IValidator<CreateStaffRequest> _createValidator = createValidator;
        private readonly IValidator<UpdateStaffRequest> _updateValidator = updateValidator;

        [HttpGet]
        [Authorize]
        [HasPermission(Permissions.Staff.View)]
        [ProducesResponseType(typeof(PagedStaffResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? clinicId,
            [FromQuery] string? role,
            [FromQuery] string? search,
            [FromQuery] bool? isDisabled,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _staffService.GetAllAsync(clinicId, role, search, isDisabled, page, pageSize, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("{id}")]
        [Authorize]
        [HasPermission(Permissions.Staff.View)]
        [ProducesResponseType(typeof(StaffDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken = default)
        {
            var result = await _staffService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost]
        [Authorize]
        [HasPermission(Permissions.Staff.Manage)]
        [ProducesResponseType(typeof(StaffDetailsResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateStaffRequest request,
            CancellationToken cancellationToken = default)
        {
            var validation = await _createValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _staffService.CreateAsync(request, User.IsAdmin(), cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpPut("{id}")]
        [Authorize]
        [HasPermission(Permissions.Staff.Manage)]
        [ProducesResponseType(typeof(StaffDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            string id,
            [FromBody] UpdateStaffRequest request,
            CancellationToken cancellationToken = default)
        {
            var validation = await _updateValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _staffService.UpdateAsync(id, request, User.IsAdmin(), cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPatch("{id}/toggle-status")]
        [Authorize]
        [HasPermission(Permissions.Staff.Manage)]
        [ProducesResponseType(typeof(StaffDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ToggleStatus(string id, CancellationToken cancellationToken = default)
        {
            var currentUserId = User.GetUserId() ?? string.Empty;
            var result = await _staffService.ToggleStatusAsync(id, currentUserId, User.IsAdmin(), cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("{id}")]
        [Authorize]
        [HasPermission(Permissions.Staff.Manage)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
        {
            var currentUserId = User.GetUserId() ?? string.Empty;
            var result = await _staffService.DeleteAsync(id, currentUserId, User.IsAdmin(), cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
