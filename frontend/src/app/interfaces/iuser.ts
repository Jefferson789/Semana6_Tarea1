export interface IUser {
  userName: string;
  email: string;
}

export interface LoginResponse {
  success: boolean;
  message: string;
  userName?: string;
  email?: string;
  sessionId?: string;
}

export interface UserInfoResponse {
  isAuthenticated: boolean;
  userName?: string;
  email?: string;
}