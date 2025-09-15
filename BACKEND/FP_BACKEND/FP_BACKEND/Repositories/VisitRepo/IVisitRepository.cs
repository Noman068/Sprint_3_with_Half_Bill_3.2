using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.VisitRepo
{
    public interface IVisitRepository
    {
        Task<CreateVisitResponse> CreateVisitAsync(CreateVisitRequest request);
        Task<UpdateVisitResponse> UpdateVisitAsync(UpdateVisitRequest request);
        Task<FinalizeVisitResponse> FinalizeVisitAsync(FinalizeVisitRequest request);
        Task<GetVisitResponse?> GetVisitByAppointmentIdAsync(int appointmentId);
        Task<IEnumerable<Visit>> GetAllVisitsAsync();
    }
}
