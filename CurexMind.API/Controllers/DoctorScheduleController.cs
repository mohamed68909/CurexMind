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
    [Route("api/doctor-schedules")]
    [ApiController]
    public class DoctorScheduleController : ControllerBase
    {
        private readonly IDoctorScheduleService _scheduleService;
        private readonly IValidator<CreateDoctorScheduleRequest> _createScheduleValidator;
        private readonly IValidator<CreateDoctorLeaveRequest> _createLeaveValidator;

        public DoctorScheduleController(
            IDoctorScheduleService scheduleService,
            IValidator<CreateDoctorScheduleRequest> createScheduleValidator,
            IValidator<CreateDoctorLeaveRequest> createLeaveValidator)
        {
            _scheduleService = scheduleService;
            _createScheduleValidator = createScheduleValidator;
            _createLeaveValidator = createLeaveValidator;
        }

        [HttpGet("doctor/{doctorId:guid}")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.View)]
        [ProducesResponseType(typeof(IReadOnlyList<DoctorScheduleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByDoctor(Guid doctorId, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.GetSchedulesByDoctorAsync(doctorId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("clinic/{clinicId:guid}")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.View)]
        [ProducesResponseType(typeof(IReadOnlyList<DoctorScheduleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByClinic(Guid clinicId, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.GetSchedulesByClinicAsync(clinicId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.Manage)]
        [ProducesResponseType(typeof(DoctorScheduleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSchedule([FromBody] CreateDoctorScheduleRequest request, CancellationToken cancellationToken)
        {
            var validation = await _createScheduleValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _scheduleService.CreateScheduleAsync(request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetByDoctor), new { doctorId = request.DoctorId }, result.Value) : result.ToProblem();
        }

        [HttpPut("{scheduleId:guid}")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.Manage)]
        [ProducesResponseType(typeof(DoctorScheduleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSchedule(Guid scheduleId, [FromBody] UpdateDoctorScheduleRequest request, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.UpdateScheduleAsync(scheduleId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("{scheduleId:guid}")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.Manage)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSchedule(Guid scheduleId, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.DeleteScheduleAsync(scheduleId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpGet("doctor/{doctorId:guid}/leaves")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.View)]
        [ProducesResponseType(typeof(IReadOnlyList<DoctorLeaveResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLeaves(Guid doctorId, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.GetLeavesByDoctorAsync(doctorId, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("doctor/{doctorId:guid}/leaves")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.Manage)]
        [ProducesResponseType(typeof(DoctorLeaveResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLeave(Guid doctorId, [FromBody] CreateDoctorLeaveRequest request, CancellationToken cancellationToken)
        {
            var validation = await _createLeaveValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var result = await _scheduleService.CreateLeaveAsync(doctorId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("leaves/{leaveId:guid}")]
        [Authorize]
        [HasPermission(Permissions.DoctorSchedule.Manage)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLeave(Guid leaveId, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.DeleteLeaveAsync(leaveId, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpGet("available-slots")]
        [Authorize]
        [ProducesResponseType(typeof(IReadOnlyList<AvailableSlotResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] Guid doctorId, [FromQuery] Guid clinicId, [FromQuery] DateOnly date, CancellationToken cancellationToken)
        {
            var result = await _scheduleService.GetAvailableSlotsAsync(doctorId, clinicId, date, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
