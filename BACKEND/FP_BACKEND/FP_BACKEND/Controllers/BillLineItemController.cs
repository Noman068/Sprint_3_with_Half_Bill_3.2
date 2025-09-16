using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Services.AuditSer;
using FP_BACKEND.Services.BillLineItemSer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin,staff,billing")]
public class BillLineItemController : ControllerBase
{
    private readonly IBillLineItemService _billLineItemService;
    private readonly IAuditService _auditService;

    public BillLineItemController(IBillLineItemService billLineItemService, IAuditService auditService)
    {
        _billLineItemService = billLineItemService;
        _auditService = auditService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateBillLineItem([FromBody] CreateBillLineItemRequest request)
    {
        var result = await _billLineItemService.CreateBillLineItemAsync(request);
        await LogAudit("CreateBillLineItem", result.Success, result.Success
            ? $"Line item added to bill {request.BillId}."
            : $"Failed to add line item to bill {request.BillId}.");
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateBillLineItem([FromBody] UpdateBillLineItemRequest request)
    {
        var updatedItem = await _billLineItemService.UpdateBillLineItemAsync(request);
        await LogAudit("UpdateBillLineItem", updatedItem != null, updatedItem != null
            ? $"Line item {request.LineItemId} updated successfully."
            : $"Failed to update line item {request.LineItemId}.");
        return updatedItem != null ? Ok(updatedItem) : NotFound($"Line item {request.LineItemId} not found.");
    }

    [HttpDelete("{lineItemId}")]
    public async Task<IActionResult> DeleteBillLineItem(int lineItemId)
    {
        var success = await _billLineItemService.DeleteBillLineItemAsync(lineItemId);
        await LogAudit("DeleteBillLineItem", success, success
            ? $"Line item {lineItemId} deleted successfully."
            : $"Failed to delete line item {lineItemId}.");
        return success ? Ok($"Line item {lineItemId} deleted.") : NotFound($"Line item {lineItemId} not found.");
    }

    [HttpGet("by-bill/{billId}")]
    public async Task<IActionResult> GetBillLineItemsByBillId(int billId)
    {
        var lineItems = await _billLineItemService.GetBillLineItemsByBillIdAsync(billId);
        await LogAudit("GetBillLineItemsByBillId", lineItems.Any(), lineItems.Any()
            ? $"Retrieved {lineItems.Count()} line items for bill {billId}."
            : $"No line items found for bill {billId}.");
        return lineItems.Any() ? Ok(lineItems) : NotFound($"No line items found for bill {billId}.");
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
