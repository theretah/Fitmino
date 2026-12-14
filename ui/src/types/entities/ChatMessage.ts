import type { ChatRole } from "../enums";

export interface ChatMessage {
  id?: number;
  role: ChatRole;
  text: string;
  createdAtUtc?: string;
  error?: boolean;
}
