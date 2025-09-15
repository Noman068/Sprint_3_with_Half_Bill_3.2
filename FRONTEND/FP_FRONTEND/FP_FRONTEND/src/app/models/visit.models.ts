// visit.models.ts

export interface VisitDto {
  VisitId: number;
  AppointmentId: number;
  Notes: string;
  IsFinalized: boolean;
}

export interface CreateVisitRequest {
  AppointmentId: number;
  Notes: string;
}

export interface CreateVisitResponse {
  VisitId: number;
  Success: boolean;
  Message: string;
}

export interface UpdateVisitRequest {
  VisitId: number;
  Notes: string;
}

export interface UpdateVisitResponse {
  Success: boolean;
  Message: string;
}

export interface FinalizeVisitResponse {
  Success: boolean;
  Message: string;
}
