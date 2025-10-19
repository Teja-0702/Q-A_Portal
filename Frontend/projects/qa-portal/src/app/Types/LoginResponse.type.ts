import { User } from "./User.type";

export interface LoginResponse {
  user: User;
  AccessToken: string;
  // RefreshToken:string;
}