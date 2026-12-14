import type { ChatRole } from "../enums";

export interface ChatMessageDTO {
  id: number;
  role: ChatRole;
  content: string;
  createdAtUtc: string;
}
