
namespace FP_BACKEND.Models.DTOs
{
    public class AppointmentDto
    {
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }
        public string ProviderName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public string Status { get; set; }
    }

    public class CreateAppointmentDto
    {
        public int PatientId { get; set; }
        public int ProviderId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public string Status { get; set; }
    }

    public class CreateAppointmentResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class UpdateAppointmentStatusDto
    {
        public int AppointmentId { get; set; }
        public string Status { get; set; }
    }

    public class UpdateAppointmentStatusResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

}