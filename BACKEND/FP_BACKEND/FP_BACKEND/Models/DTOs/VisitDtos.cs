namespace FP_BACKEND.Models.DTOs
{
    public class CreateVisitRequest
    {
        public int AppointmentId { get; set; }
        public string Notes { get; set; }
    }

    public class CreateVisitResponse
    {
        public int VisitId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class UpdateVisitRequest
    {
        public int VisitId { get; set; }
        public string Notes { get; set; }
    }

    public class UpdateVisitResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class FinalizeVisitRequest
    {
        public int VisitId { get; set; }
    }

    public class FinalizeVisitResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class GetVisitResponse
    {
        public int VisitId { get; set; }
        public int AppointmentId { get; set; }
        public string Notes { get; set; }
        public bool IsFinalized { get; set; }
    }
}
