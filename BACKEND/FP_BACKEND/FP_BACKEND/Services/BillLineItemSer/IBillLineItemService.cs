using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Services.BillLineItemSer
{
    public interface IBillLineItemService
    {
        Task<CreateBillLineItemResponse> CreateBillLineItemAsync(CreateBillLineItemRequest request);
        Task<IEnumerable<BillLineItem>> GetBillLineItemsByBillIdAsync(int billId);

        Task<UpdateBillLineItemResponse> UpdateBillLineItemAsync(UpdateBillLineItemRequest request);
        Task<bool> DeleteBillLineItemAsync(int lineItemId);
    }
}
