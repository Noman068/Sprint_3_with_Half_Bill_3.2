// -------- Bill DTOs --------
export interface BillDto {
  BillId: number;
  VisitId: number;
  IsFinalized: boolean;
  TotalAmount: number;
  
}

export interface CreateBillRequest {
  VisitId: number;
}

export interface CreateBillResponse {
  BillId: number;
  Success: boolean;
  Message: string;
}

export interface FinalizeBillResponse {
  Success: boolean;
  Message: string;
  TotalAmount: number;
}

export interface UpdateBillRequest {
  BillId: number;
  IsFinalized?: boolean;
  TotalAmount?: number;
}

export interface UpdateBillResponse {
  Success: boolean;
  Message: string;
}

// -------- Bill Line Items --------
export interface BillLineItemDto {
  LineItemId: number;
  BillId: number;
  Description: string;
  Quantity: number;
  UnitPrice: number;
  Total: number;
}

export interface CreateBillLineItemRequest {
  BillId: number;
  Description: string;
  Quantity: number;
  UnitPrice: number;
}

export interface CreateBillLineItemResponse {
  LineItemId: number;
  Success: boolean;
  Message: string;
}

export interface UpdateBillLineItemRequest {
  LineItemId: number;
  Description?: string;
  Quantity?: number;
  UnitPrice?: number;
}

export interface UpdateBillLineItemResponse {
  LineItemId: number;
  Success: boolean;
  Message: string;
}
