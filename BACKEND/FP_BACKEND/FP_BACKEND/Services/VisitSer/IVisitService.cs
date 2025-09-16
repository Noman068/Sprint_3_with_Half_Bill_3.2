using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Services.VisitSer
{
    public interface IVisitService
    {
        Task<CreateVisitResponse> CreateVisitAsync(CreateVisitRequest request);
        Task<UpdateVisitResponse> UpdateVisitAsync(UpdateVisitRequest request);
        Task<FinalizeVisitResponse> FinalizeVisitAsync(FinalizeVisitRequest request);
        Task<GetVisitResponse?> GetVisitByAppointmentIdAsync(int appointmentId);
        Task<IEnumerable<Visit>> GetAllVisitsAsync();
    }
}
