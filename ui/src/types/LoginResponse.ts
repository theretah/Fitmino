import type { User } from "./entities/User";

/** Tokens travel only in HttpOnly cookies, so the body carries just the lifetime and the user. */
export interface LoginResponse {
  expiresInSeconds: number;
  user: User;
}
