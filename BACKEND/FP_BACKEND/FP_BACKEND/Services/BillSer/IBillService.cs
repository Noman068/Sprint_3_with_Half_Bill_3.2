using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Services.BillSer
{
    public interface IBillService
    {
        Task<CreateBillResponse> CreateBillAsync(CreateBillRequest request);
        Task<FinalizeBillResponse> FinalizeBillAsync(FinalizeBillRequest request);
        Task<GetBillResponse?> GetBillByVisitIdAsync(int visitId);
        Task<IEnumerable<Bill>> GetAllBillsAsync();

        Task<UpdateBillResponse> UpdateBillAsync(UpdateBillRequest request);
        Task<bool> DeleteBillAsync(int billId);
    }
}
