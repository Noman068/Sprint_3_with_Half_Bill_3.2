namespace FP_BACKEND.Models.Domain
{
    public class Bill
    {
        public int BillId { get; set; }
        public int VisitId { get; set; }
        public bool IsFinalized { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class BillLineItem
    {
        public int LineItemId { get; set; }
        public int BillId { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }
}
