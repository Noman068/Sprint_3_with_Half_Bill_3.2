using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.AppointmentRepo
{
    public interface IAppointmentRepository
    {
        Task<CreateAppointmentResponse> CreateAppointmentAsync(CreateAppointmentDto request);
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();

        Task<UpdateAppointmentStatusResponse> UpdateAppointmentStatusAsync(UpdateAppointmentStatusDto req);
    }
}