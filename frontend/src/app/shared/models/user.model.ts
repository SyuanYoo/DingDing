export interface User {
  id: string;
  account: string;
  name?: string;
  email?: string;
  phone?: string;
  role: string;
  createdAt: string;
}

export interface LoginRequest {
  account: string;
  password: string;
}

export interface RegisterRequest {
  account: string;
  password: string;
  name?: string;
  email?: string;
  phone?: string;
}

export interface LoginResponse {
  token: string;
  account: string;
  name?: string;
  role: string;
  expiresAt: string;
}
