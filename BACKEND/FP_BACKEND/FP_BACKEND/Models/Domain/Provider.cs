namespace FP_BACKEND.Models.Domain
{
    public class Provider
    {
        public int ProviderId { get; set; }
        public string FullName { get; set; } = string.Empty;
 
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string EmergencyPhone { get; set; } = string.Empty;

        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0); 
        public TimeSpan EndTime { get; set; } = new TimeSpan(17, 0, 0);   
        public TimeSpan BreakStart { get; set; } = new TimeSpan(12, 0, 0); 
        public TimeSpan BreakEnd { get; set; } = new TimeSpan(13, 0, 0);   
    }
}
