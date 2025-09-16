namespace FP_BACKEND.Models.Domain
{
    public class Visit
    {

        public int VisitId { get; set; }
        public int AppointmentId { get; set; }
        public string Notes { get; set; }
        public bool IsFinalized { get; set; }

    }
}
