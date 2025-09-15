export interface CreatePatientRequest {
  Firstname: string;
  Lastname: string;
  Gender: string;
  UserAddress: string;
  Email: string;
  PhoneNo: string;
  EmergencyPhone: string;
}

export interface CreatePatientResponse {
  PatientId: number;
  Success: boolean;
  Message: string;
}

export interface UpdatePatientRequest {
  PatientId: number;
  Firstname: string;
  Lastname: string;
  Gender: string;
  UserAddress: string;
  Email: string;
  PhoneNo: string;
  EmergencyPhone: string;
}

export interface UpdatePatientResponse {
  Success: boolean;
  Message: string;
}

export interface PatientDto {
  PatientId: number;
  Firstname: string;
  Lastname: string;
  Gender: string;
  UserAddress: string;
  Email: string;
  PhoneNo: string;
  EmergencyPhone: string;
}

export interface DeletePatientRequest {
  PatientId: number;
}

export interface DeletePatientResponse {
  Success: boolean;
  Message: string;
}

export interface SearchPatientRequest {
  FullName: string;
}
