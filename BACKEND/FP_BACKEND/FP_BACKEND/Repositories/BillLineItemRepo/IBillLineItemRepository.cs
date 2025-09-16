using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Repositories.BillLineItemRepo
{
    public interface IBillLineItemRepository
    {
        Task<CreateBillLineItemResponse> CreateBillLineItemAsync(CreateBillLineItemRequest request);
        Task<IEnumerable<BillLineItem>> GetBillLineItemsByBillIdAsync(int billId);

        Task<UpdateBillLineItemResponse> UpdateBillLineItemAsync(UpdateBillLineItemRequest req);
        Task<bool> DeleteBillLineItemAsync(int lineItemId);
    }
}