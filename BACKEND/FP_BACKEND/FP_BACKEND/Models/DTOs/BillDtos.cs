namespace FP_BACKEND.Models.DTOs
{
    // -------- Bill DTOs --------

    public class CreateBillRequest
    {
        public int VisitId { get; set; }
    }

    public class CreateBillResponse
    {
        public int BillId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class FinalizeBillRequest
    {
        public int BillId { get; set; }
    }

    public class FinalizeBillResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class GetBillResponse
    {
        public int BillId { get; set; }
        public int VisitId { get; set; }
        public bool IsFinalized { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class UpdateBillRequest
    {
        public int BillId { get; set; }
        public bool? IsFinalized { get; set; } 
        public decimal? TotalAmount { get; set; }
    }

    public class UpdateBillResponse
    {
        public int BillId { get; set; }
        public int VisitId { get; set; }
        public bool IsFinalized { get; set; }
        public decimal TotalAmount { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class DeleteBillRequest
        {
            public int BillId { get; set; }
        }

        public class DeleteBillResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }



    public class CreateBillLineItemRequest
    {
        public int BillId { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CreateBillLineItemResponse
    {
        public int LineItemId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class GetBillLineItemResponse
    {
        public int LineItemId { get; set; }
        public int BillId { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }

    public class UpdateBillLineItemRequest
    {
        public int LineItemId { get; set; }
        public string? Description { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
    }

    public class UpdateBillLineItemResponse
    {
        public int LineItemId { get; set; }
        public int BillId { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }


    public class DeleteBillLineItemRequest
    {
        public int LineItemId { get; set; }
    }

    public class DeleteBillLineItemResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }




}