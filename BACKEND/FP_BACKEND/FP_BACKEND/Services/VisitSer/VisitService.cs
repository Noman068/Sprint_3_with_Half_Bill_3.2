using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.VisitRepo;

namespace FP_BACKEND.Services.VisitSer
{
    public class VisitService : IVisitService
    {
        private readonly IVisitRepository _repo;

        public VisitService(IVisitRepository repo)
        {
            _repo = repo;
        }

        public async Task<CreateVisitResponse> CreateVisitAsync(CreateVisitRequest request)
        {
            if (request.AppointmentId <= 0)
            {
                return new CreateVisitResponse
                {
                    Success = false,
                    Message = "Invalid Appointment ID."
                };
            }

            return await _repo.CreateVisitAsync(request);
        }

        public async Task<UpdateVisitResponse> UpdateVisitAsync(UpdateVisitRequest request)
        {
            if (request.VisitId <= 0)
            {
                return new UpdateVisitResponse
                {
                    Success = false,
                    Message = "Invalid Visit ID."
                };
            }

            return await _repo.UpdateVisitAsync(request);
        }

        public async Task<FinalizeVisitResponse> FinalizeVisitAsync(FinalizeVisitRequest request)
        {
            if (request.VisitId <= 0)
            {
                return new FinalizeVisitResponse
                {
                    Success = false,
                    Message = "Invalid Visit ID."
                };
            }

            return await _repo.FinalizeVisitAsync(request);
        }

        public async Task<GetVisitResponse?> GetVisitByAppointmentIdAsync(int appointmentId)
        {
            if (appointmentId <= 0)
            {
                return null;
            }

            return await _repo.GetVisitByAppointmentIdAsync(appointmentId);
        }

        public async Task<IEnumerable<Visit>> GetAllVisitsAsync()
        {
            return await _repo.GetAllVisitsAsync();
        }
    }
}
