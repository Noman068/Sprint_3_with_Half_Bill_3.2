using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.BillLineItemRepo;

namespace FP_BACKEND.Services.BillLineItemSer
{
    public class BillLineItemService : IBillLineItemService
    {
        private readonly IBillLineItemRepository _repo;

        public BillLineItemService(IBillLineItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<CreateBillLineItemResponse> CreateBillLineItemAsync(CreateBillLineItemRequest request)
        {
            if (request.BillId <= 0)
            {
                return new CreateBillLineItemResponse
                {
                    Success = false,
                    Message = "Invalid Bill ID."
                };
            }

            if (string.IsNullOrWhiteSpace(request.Description))
            {
                return new CreateBillLineItemResponse
                {
                    Success = false,
                    Message = "Description is required."
                };
            }

            if (request.Quantity <= 0 || request.UnitPrice <= 0)
            {
                return new CreateBillLineItemResponse
                {
                    Success = false,
                    Message = "Quantity and Unit Price must be greater than 0."
                };
            }

            return await _repo.CreateBillLineItemAsync(request);
        }

        public async Task<IEnumerable<BillLineItem>> GetBillLineItemsByBillIdAsync(int billId)
        {
            if (billId <= 0)
            {
                return Enumerable.Empty<BillLineItem>();
            }

            return await _repo.GetBillLineItemsByBillIdAsync(billId);
        }

        public async Task<UpdateBillLineItemResponse> UpdateBillLineItemAsync(UpdateBillLineItemRequest request)
        {
            if (request.LineItemId <= 0)
                return null;

            return await _repo.UpdateBillLineItemAsync(request);
        }

        public async Task<bool> DeleteBillLineItemAsync(int lineItemId)
        {
            if (lineItemId <= 0)
                return false;

            return await _repo.DeleteBillLineItemAsync(lineItemId);
        }
    }
}
