using CurexMind.API.Abstractions;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Stay.Requests;
using CurexMind.API.Contracts.Stay.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurexMind.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StayController : ControllerBase
    {
        private readonly IStayService _stayService;

        public StayController(IStayService stayService)
        {
            _stayService = stayService;
        }

        
        [HttpPost]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Nurse.Name}")]
        [ProducesResponseType(typeof(StayDetailsResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateStay([FromBody] CreateStayRequest request, CancellationToken cancellationToken)
        {
            var result = await _stayService.CreateStayAsync(request, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetStayById), new { stayId = result.Value.StayId }, result.Value)
                : result.ToProblem();
        }

       
        [HttpPut("{stayId:guid}")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Nurse.Name}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> UpdateStay(Guid stayId, [FromBody] UpdateStayRequest request, CancellationToken cancellationToken)
        {
            var result = await _stayService.UpdateStayAsync(stayId, request, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

       
        [HttpDelete("{stayId:guid}")]
        [Authorize(Roles = DefaultRoles.Admin.Name)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteStay(Guid stayId, CancellationToken cancellationToken)
        {
            var result = await _stayService.DeleteStayAsync(stayId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPut("{stayId:guid}/checkout")]
        [HttpPut("/api/stays/{stayId:guid}/checkout")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Nurse.Name},{DefaultRoles.Receptionist.Name}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CheckoutStay(Guid stayId, CancellationToken cancellationToken)
        {
            var result = await _stayService.CheckoutStayAsync(stayId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

       
        [HttpGet("{stayId:guid}")]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Nurse.Name},{DefaultRoles.Patient.Name}")]
        [ProducesResponseType(typeof(StayDetailsResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStayById(Guid stayId, CancellationToken cancellationToken)
        {
            var isAuthorizedStaff =
                User.IsAdmin() ||
                User.IsInRole(DefaultRoles.Manager.Name) ||
                User.IsInRole(DefaultRoles.Receptionist.Name) ||
                User.IsInRole(DefaultRoles.Doctor.Name) ||
                User.IsInRole(DefaultRoles.Nurse.Name);

            Guid? callerPatientId = null;
            if (!isAuthorizedStaff)
            {
                callerPatientId = User.GetPatientId();
                if (!callerPatientId.HasValue)
                    return Forbid();
            }

            var result = await _stayService.GetStayByIdAsync(stayId, cancellationToken);
            if (!result.IsSuccess) return result.ToProblem();

            if (!isAuthorizedStaff && callerPatientId != result.Value.Patient.PatientId)
                return Forbid();

            return Ok(result.Value);
        }

       
        [HttpGet]
        [Authorize(Roles = $"{DefaultRoles.Admin.Name},{DefaultRoles.Manager.Name},{DefaultRoles.Receptionist.Name},{DefaultRoles.Doctor.Name},{DefaultRoles.Nurse.Name}")]
        [ProducesResponseType(typeof(PagedStayResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllStays(
            [FromQuery] string? department,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _stayService.GetAllStaysAsync(department, status, page, pageSize, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}