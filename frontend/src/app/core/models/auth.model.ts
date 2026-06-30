export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  name?: string;
}

export interface AuthResponse {
  token: string;
  email: string;
  name: string;
  role: 'Common' | 'Admin';
}

export interface CurrentUser {
  email: string;
  name: string;
  role: 'Common' | 'Admin';
  isAdmin: boolean;
}
