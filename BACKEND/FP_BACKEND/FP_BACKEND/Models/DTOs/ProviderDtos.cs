namespace FP_BACKEND.Models.DTOs
{
    // Create Provider
    public class CreateProviderRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string EmergencyPhone { get; set; } = string.Empty;
    }

    public class CreateProviderResponse
    {
        public int ProviderId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // Update Provider
    public class UpdateProviderRequest
    {
        public int ProviderId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } =string.Empty;
        public string EmergencyPhone { get; set; } = string.Empty;
    }

    public class UpdateProviderResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // Provider DTO
    public class ProviderDto
    {
        public int ProviderId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string EmergencyPhone { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public TimeSpan BreakStart { get; set; }
        public TimeSpan BreakEnd { get; set; }
    }

    // Delete Provider
    public class DeleteProviderRequest
    {
        public int ProviderId { get; set; }
    }

    public class DeleteProviderResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // Search Provider
    public class SearchProviderRequest
    {
        public string FullName { get; set; } = string.Empty;
    }

}
