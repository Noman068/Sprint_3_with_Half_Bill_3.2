using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Services.AppointmentSer
{
    public interface IAppointmentService
    {
        Task<CreateAppointmentResponse> CreateAppointmentAsync(CreateAppointmentDto request);
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();

        Task<UpdateAppointmentStatusResponse> UpdateAppointmentStatusAsync(UpdateAppointmentStatusDto req);

    }
}
