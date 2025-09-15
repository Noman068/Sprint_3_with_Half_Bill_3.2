using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.AppointmentRepo;

namespace FP_BACKEND.Services.AppointmentSer
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<CreateAppointmentResponse> CreateAppointmentAsync(CreateAppointmentDto request)
        {
            
            if (request.PatientId <= 0 ||
                request.ProviderId <= 0 ||
                request.AppointmentDate == default ||
                request.StartTime == default ||
                request.EndTime == default)
            {
                return new CreateAppointmentResponse
                {
                    Success = false,
                    Message = "All fields are required and must be valid."
                };
            }

            if (request.EndTime <= request.StartTime)
            {
                return new CreateAppointmentResponse
                {
                    Success = false,
                    Message = "EndTime must be greater than StartTime."
                };
            }

            try
            {
               
                return await _appointmentRepository.CreateAppointmentAsync(request);
            }
            catch (Exception ex)
            {
              
                return new CreateAppointmentResponse
                {
                    Success = false,
                    Message = $"Error creating appointment: {ex.Message}"
                };
            }
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            try
            {
                return await _appointmentRepository.GetAllAppointmentsAsync();
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Error fetching appointments: {ex.Message}");
                return new List<AppointmentDto>();
            }
        }

        public async Task<UpdateAppointmentStatusResponse> UpdateAppointmentStatusAsync(UpdateAppointmentStatusDto req)
        {
            if (req.AppointmentId <= 0 || string.IsNullOrWhiteSpace(req.Status))
            {
                return new UpdateAppointmentStatusResponse
                {
                    Success = false,
                    Message = "AppointmentId and Status are required and must be valid."
                };
            }
            try
            {
                return await _appointmentRepository.UpdateAppointmentStatusAsync(req);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating appointment status: {ex.Message}");
                return new UpdateAppointmentStatusResponse { 
                     
                    Success = false,
                    Message = $"Error updating appointment status: {ex.Message}"
                };
            }
        }

    }
}
