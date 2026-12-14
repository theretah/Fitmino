import {
  useMutation,
  useQuery,
  useQueryClient,
  type QueryClient,
} from "@tanstack/react-query";
import type { LogDTO } from "../types/entities/LogDTO";
import type { SaveLogRequest } from "../types/entities/SaveLogRequest";
import { api } from "./api";

export const LOGS_KEY = ["logs"] as const;
export const SUMMARY_KEY = ["dashboard-summary"] as const;
export const CALCULATIONS_KEY = ["profile-calculations"] as const;

/** Everything derived from the logs has to be reloaded after the logs change. */
export const invalidateLogData = (qc: QueryClient) =>
  Promise.all([
    qc.invalidateQueries({ queryKey: LOGS_KEY }),
    qc.invalidateQueries({ queryKey: SUMMARY_KEY }),
    qc.invalidateQueries({ queryKey: CALCULATIONS_KEY }),
  ]);

/** All of the user's daily logs, newest first. */
export const useLogs = () =>
  useQuery({
    queryKey: LOGS_KEY,
    queryFn: async () => (await api.get<LogDTO[]>("/api/logs")).data,
  });

export const useAddLog = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (request: SaveLogRequest) =>
      (await api.post<LogDTO>("/api/logs", request)).data,
    onSuccess: () => invalidateLogData(qc),
  });
};

export const useDeleteLog = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (id: string) => {
      await api.delete(`/api/logs/${encodeURIComponent(id)}`);
    },
    onSuccess: () => invalidateLogData(qc),
  });
};

/** Adds 14 days of sample data (skipping dates that already have a log). */
export const useLoadDemoLogs = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async () =>
      (await api.post<{ added: number }>("/api/logs/demo")).data,
    onSuccess: () => invalidateLogData(qc),
  });
};
