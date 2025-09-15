export interface CreateProviderRequest {
  FirstName: string;
  LastName: string;
  Email: string;
  Phone: string;
  EmergencyPhone: string;
}

export interface CreateProviderResponse {
  ProviderId: number;
  Success: boolean;
  Message: string;
}

export interface UpdateProviderRequest {
  ProviderId: number;
  FirstName: string;
  LastName: string;
  Email: string;
  Phone: string;
  EmergencyPhone: string;
}

export interface UpdateProviderResponse {
  Success: boolean;
  Message: string;
}

export interface ProviderDto {
  ProviderId: number;
  FullName: string;
  Email: string;
  Phone: string;
  EmergencyPhone: string;
  StartTime: string;   
  EndTime: string;
  BreakStart: string;
  BreakEnd: string;
}




export interface DeleteProviderResponse {
  Success: boolean;
  Message: string;
}

export interface SearchProviderRequest {
  FullName: string;
}
