using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.BillRepo;

namespace FP_BACKEND.Services.BillSer
{
    public class BillService : IBillService
    {
        private readonly IBillRepository _repo;

        public BillService(IBillRepository repo)
        {
            _repo = repo;
        }

        public async Task<CreateBillResponse> CreateBillAsync(CreateBillRequest request)
        {
            if (request.VisitId <= 0)
            {
                return new CreateBillResponse
                {
                    Success = false,
                    Message = "Invalid Visit ID."
                };
            }

            return await _repo.CreateBillAsync(request);
        }

        public async Task<FinalizeBillResponse> FinalizeBillAsync(FinalizeBillRequest request)
        {
            if (request.BillId <= 0)
            {
                return new FinalizeBillResponse
                {
                    Success = false,
                    Message = "Invalid Bill ID."
                };
            }

            return await _repo.FinalizeBillAsync(request);
        }

        public async Task<GetBillResponse?> GetBillByVisitIdAsync(int visitId)
        {
            if (visitId <= 0)
            {
                return null;
            }

            return await _repo.GetBillByVisitIdAsync(visitId);
        }

        public async Task<IEnumerable<Bill>> GetAllBillsAsync()
        {
            return await _repo.GetAllBillsAsync();
        }

        public async Task<UpdateBillResponse> UpdateBillAsync(UpdateBillRequest request)
        {
            if (request.BillId <= 0)
                return null;

            return await _repo.UpdateBillAsync(request);
        }

        public async Task<bool> DeleteBillAsync(int billId)
        {
            if (billId <= 0)
                return false;

            return await _repo.DeleteBillAsync(billId);
        }
    }
}
