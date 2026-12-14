import { useMutation, useQuery } from "@tanstack/react-query";
import type { ChatResponse } from "../types/entities/ChatResponse";
import type { ChatMessageDTO } from "../types/entities/ChatMessageDTO";
import { api } from "./api";

export const COACH_MESSAGES_KEY = ["coach-messages"] as const;

export const useCoachMessages = () =>
  useQuery({
    queryKey: COACH_MESSAGES_KEY,
    queryFn: async () =>
      (await api.get<ChatMessageDTO[]>("/api/coach/messages")).data,
  });

/** The API persists the message and reply; only the new message is posted. */
export const useCoachChat = () =>
  useMutation({
    mutationFn: async (message: string) =>
      (await api.post<ChatResponse>("/api/coach/chat", { message })).data,
  });
