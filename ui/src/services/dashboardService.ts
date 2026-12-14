import { useQuery } from "@tanstack/react-query";
import type { DashboardSummaryDTO } from "../types/DashboardSummaryDTO";
import { api } from "./api";
import { SUMMARY_KEY } from "./logService";

/** The dashboard cards' numbers. Null while the user has no logs (the API answers 204). */
export const useDashboardSummary = () =>
  useQuery({
    queryKey: SUMMARY_KEY,
    queryFn: async (): Promise<DashboardSummaryDTO | null> => {
      const { data } = await api.get<DashboardSummaryDTO | "">(
        "/api/dashboard/summary"
      );
      return data == null || data === "" ? null : data;
    },
  });
