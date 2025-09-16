using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FP_BACKEND.Services.AuditSer;
using FP_BACKEND.Services.ProviderSer;

namespace FP_BACKEND.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class ProviderController : ControllerBase
    {
        private readonly IProviderService _providerService;
        private readonly IAuditService _auditService;

        public ProviderController(IProviderService providerService, IAuditService auditService)
        {
            _providerService = providerService;
            _auditService = auditService;
        }

        [HttpGet("all")]
        [Authorize(Roles = "admin,staff,clinician")]
        public async Task<IActionResult> GetAllProviders()
        {
            var providers = await _providerService.GetAllProvidersAsync();

            await _auditService.LogAuditAsync(new Audit(
                "GetAllProviders",
                true,
                DateTime.Now,
                $"Retrieved {providers.Count()} providers.",
                GetCurrentUserId()
            ));

            return Ok(providers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> GetProviderById(int id)
        {
            var provider = await _providerService.GetProviderByIdAsync(id);

            await _auditService.LogAuditAsync(new Audit(
                "GetProviderById",
                provider != null,
                DateTime.Now,
                provider != null
                    ? $"Provider {id} retrieved successfully."
                    : $"Provider {id} not found.",
                GetCurrentUserId()
            ));

            if (provider == null) return NotFound(new { Success = false, Message = $"Provider {id} not found." });
            return Ok(provider);
        }

        [HttpPost("create")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> CreateProvider([FromBody] CreateProviderRequest request)
        {
            var response = await _providerService.CreateProviderAsync(request);

            await _auditService.LogAuditAsync(new Audit(
                "CreateProvider",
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
        public async Task<IActionResult> UpdateProvider([FromBody] UpdateProviderRequest request)
        {
            var response = await _providerService.UpdateProviderAsync(request);
            Audit audit = new Audit(
                "UpdateProvider",
                response.Success,
                DateTime.Now,
                response.Message,
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> DeleteProvider(int id)
        {
            var response = await _providerService.DeleteProviderAsync(new DeleteProviderRequest { ProviderId = id });

            Audit audit = new Audit(
                "DeleteProvider",
                response.Success,
                DateTime.Now,
                response.Message,
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            if (response.Success) return Ok(response);
            return BadRequest(response);
        }


        [HttpPost("search")]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> SearchProvider([FromBody] SearchProviderRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest("Full name is required for search.");
            }

            var providers = await _providerService.SearchProviderByNameAsync(request.FullName);


            var audit = new Audit(
                "SearchProvider",
                true,
                DateTime.Now,
                $"Searched provider by name: {request.FullName}, found {providers.Count()} record(s).",
                GetCurrentUserId()
            );
            await _auditService.LogAuditAsync(audit);

            return Ok(providers);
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
