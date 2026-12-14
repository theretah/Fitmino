import type { ChatMessageDTO } from "./ChatMessageDTO";

export interface ChatResponse {
  userMessage: ChatMessageDTO;
  reply: ChatMessageDTO;
}
