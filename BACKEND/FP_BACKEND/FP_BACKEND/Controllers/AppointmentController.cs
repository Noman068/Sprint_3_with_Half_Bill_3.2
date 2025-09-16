using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Services.AppointmentSer;
using FP_BACKEND.Services.AuditSer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FP_BACKEND.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IAuditService _auditService;

        public AppointmentController(IAppointmentService appointmentService, IAuditService auditService)
        {
            _appointmentService = appointmentService;
            _auditService = auditService;
        }

        [HttpGet("all")]
        [Authorize(Roles = "admin,staff,clinician")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();

            await _auditService.LogAuditAsync(new Audit(
                "GetAllAppointments",
                true,
                DateTime.Now,
                $"Retrieved {appointments.Count()} appointments.",
                GetCurrentUserId()
            ));

            return Ok(appointments);
        }

        [HttpPost("create")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto request)
        {
            var response = await _appointmentService.CreateAppointmentAsync(request);

            await _auditService.LogAuditAsync(new Audit(
                "CreateAppointment",
                response.Success,
                DateTime.Now,
                response.Message,
                GetCurrentUserId()
            ));

            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [HttpPut("update")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> UpdateAppointment([FromBody] UpdateAppointmentStatusDto request)
        {
            UpdateAppointmentStatusResponse response = await _appointmentService.UpdateAppointmentStatusAsync(request);
            await _auditService.LogAuditAsync(new Audit(
                "UpdateAppointment",
                response.Success,
                DateTime.Now,
                response.Message,
                GetCurrentUserId()
            ));
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub");

            if (userIdClaim == null)
                throw new Exception("UserId not found in token.");

            return int.Parse(userIdClaim.Value);
        }
    }
}
