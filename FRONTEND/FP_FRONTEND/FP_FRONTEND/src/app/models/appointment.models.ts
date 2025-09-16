export interface AppointmentDto {
  AppointmentId: number;
  PatientName: string;
  ProviderName: string;
  AppointmentDate: string;
  StartTime: string;
  EndTime: string;
  Status: string;
}

export interface CreateAppointmentDto {
  PatientId: number;
  ProviderId: number;
  AppointmentDate: string;
  StartTime: string;
  EndTime: string;
  Status: string;
}

export interface CreateAppointmentResponse {
  Success: boolean;
  Message: string;
}

export interface UpdateAppointmentStatusDto {
  AppointmentId: number;
  Status: string;
}

export interface UpdateAppointmentStatusResponse {
  Success: boolean;
  Message: string;
}
