using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Services.AuditSer;
using FP_BACKEND.Services.BillSer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin,staff,billing")]
public class BillController : ControllerBase
{
    private readonly IBillService _billService;
    private readonly IAuditService _auditService;

    public BillController(IBillService billService, IAuditService auditService)
    {
        _billService = billService;
        _auditService = auditService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateBill([FromBody] CreateBillRequest request)
    {
        var result = await _billService.CreateBillAsync(request);
        await LogAudit("CreateBill", result.Success, result.Success
            ? $"Bill created for visit {request.VisitId}."
            : $"Failed to create bill for visit {request.VisitId}.");
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("finalize/{id}")]
    public async Task<IActionResult> FinalizeBill(int id)
    {
        var result = await _billService.FinalizeBillAsync(new FinalizeBillRequest { BillId = id });
        await LogAudit("FinalizeBill", result.Success, result.Success
            ? $"Bill {id} finalized successfully."
            : $"Failed to finalize bill {id}.");
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateBill([FromBody] UpdateBillRequest request)
    {
        var updatedBill = await _billService.UpdateBillAsync(request);
        await LogAudit("UpdateBill", updatedBill != null, updatedBill != null
            ? $"Bill {request.BillId} updated successfully."
            : $"Failed to update bill {request.BillId}.");
        return updatedBill != null ? Ok(updatedBill) : NotFound($"Bill {request.BillId} not found.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBill(int id)
    {
        var success = await _billService.DeleteBillAsync(id);
        await LogAudit("DeleteBill", success, success
            ? $"Bill {id} deleted successfully."
            : $"Failed to delete bill {id}.");
        return success ? Ok($"Bill {id} deleted.") : NotFound($"Bill {id} not found.");
    }

    [HttpGet("by-visit/{visitId}")]
    public async Task<IActionResult> GetBillByVisitId(int visitId)
    {
        var bill = await _billService.GetBillByVisitIdAsync(visitId);
        await LogAudit("GetBillByVisitId", bill != null, bill != null
            ? $"Retrieved bill for visit {visitId}."
            : $"No bill found for visit {visitId}.");
        return bill != null ? Ok(bill) : NotFound($"No bill found for visit {visitId}.");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllBills()
    {
        var bills = await _billService.GetAllBillsAsync();
        await LogAudit("GetAllBills", true, $"Retrieved {bills.Count()} bills.");
        return Ok(bills);
    }

    private async Task LogAudit(string action, bool success, string message)
    {
        var audit = new Audit(action, success, DateTime.Now, message, GetCurrentUserId());
        await _auditService.LogAuditAsync(audit);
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
