export interface LoginRequest {
  email: string;
  Password: string;
}

export interface AuthResponse {
  Token: string;
  Firstname: string;
  Lastname: string;
  Role: string;
}

export interface SignupRequest {
  Firstname: string;
  Lastname: string;
  PasswordHash: string;
  ConfirmPassword: string;
  address: string;
  email: string;
  phone: string;
  Role: string;
  RoleId: number;
}

export interface SignupResponse {
  userId: number;
  Firstname: string;
  Lastname: string;
  address: string;
  email: string;
  phone: string;
  RoleId: number;
  Success: boolean;
  Message: string;
}

export interface User {
  UserId?: number; 
  Firstname: string;
  Lastname: string;
  Role: string;
  Token: string;
}
