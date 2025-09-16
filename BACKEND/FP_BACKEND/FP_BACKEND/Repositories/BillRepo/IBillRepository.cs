using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.BillRepo
{
    public interface IBillRepository
    {
        Task<CreateBillResponse> CreateBillAsync(CreateBillRequest request);
        Task<FinalizeBillResponse> FinalizeBillAsync(FinalizeBillRequest request);
        Task<GetBillResponse?> GetBillByVisitIdAsync(int visitId);
        Task<IEnumerable<Bill>> GetAllBillsAsync();

        Task<UpdateBillResponse> UpdateBillAsync(UpdateBillRequest req);
        Task<bool> DeleteBillAsync(int billId);
    }
}
