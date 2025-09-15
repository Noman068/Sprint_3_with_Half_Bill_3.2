using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FP_BACKEND.Services.AuditSer;
using FP_BACKEND.Services.VisitSer;

namespace FP_BACKEND.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin,staff")]
    public class VisitController : ControllerBase
    {
        private readonly IVisitService _visitService;
        private readonly IAuditService _auditService;

        public VisitController(IVisitService visitService, IAuditService auditService)
        {
            _visitService = visitService;
            _auditService = auditService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateVisit([FromBody] CreateVisitRequest request)
        {
            var result = await _visitService.CreateVisitAsync(request);

            var audit = new Audit(
                "CreateVisit",
                result.Success,
                DateTime.Now,
                result.Success
                    ? $"Visit for appointment {request.AppointmentId} created successfully."
                    : $"Failed to create visit for appointment {request.AppointmentId}.",
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateVisit([FromBody] UpdateVisitRequest request)
        {
            var result = await _visitService.UpdateVisitAsync(request);

            var audit = new Audit(
                "UpdateVisit",
                result.Success,
                DateTime.Now,
                result.Success
                    ? $"Visit {request.VisitId} updated successfully."
                    : $"Failed to update visit {request.VisitId}.",
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("finalize/{id}")]
        public async Task<IActionResult> FinalizeVisit(int id)
        {
            var result = await _visitService.FinalizeVisitAsync(new FinalizeVisitRequest { VisitId = id });

            var audit = new Audit(
                "FinalizeVisit",
                result.Success,
                DateTime.Now,
                result.Success
                    ? $"Visit {id} finalized successfully."
                    : $"Failed to finalize visit {id}.",
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("by-appointment/{appointmentId}")]
        public async Task<IActionResult> GetVisitByAppointmentId(int appointmentId)
        {
            var visit = await _visitService.GetVisitByAppointmentIdAsync(appointmentId);

            var audit = new Audit(
                "GetVisitByAppointmentId",
                visit != null,
                DateTime.Now,
                visit != null
                    ? $"Retrieved visit for appointment {appointmentId}."
                    : $"No visit found for appointment {appointmentId}.",
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            if (visit != null) return Ok(visit);
            return NotFound($"No visit found for appointment {appointmentId}.");
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllVisits()
        {
            var visits = await _visitService.GetAllVisitsAsync();

            var audit = new Audit(
                "GetAllVisits",
                true,
                DateTime.Now,
                $"Retrieved {visits.Count()} visits.",
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            return Ok(visits);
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
