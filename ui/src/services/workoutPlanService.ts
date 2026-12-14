import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import type {
  GeneratedWorkoutPlan,
  GeneratePlanRequest,
  SavedWorkoutPlan,
} from "../types/entities/WorkoutPlan";
import { api } from "./api";

const PLANS_KEY = ["workout-plans"] as const;

export const useSavedPlans = () =>
  useQuery({
    queryKey: PLANS_KEY,
    queryFn: async () =>
      (await api.get<SavedWorkoutPlan[]>("/api/workout-plans")).data,
  });

/** Asks the AI coach for a new plan. Nothing is stored until the plan is saved. */
export const useGeneratePlan = () =>
  useMutation({
    mutationFn: async (request: GeneratePlanRequest) =>
      (await api.post<GeneratedWorkoutPlan>("/api/workout-plans/generate", request)).data,
  });

export const useSavePlan = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (plan: GeneratedWorkoutPlan) =>
      (await api.post<SavedWorkoutPlan>("/api/workout-plans", plan)).data,
    onSuccess: () => qc.invalidateQueries({ queryKey: PLANS_KEY }),
  });
};

export const useDeletePlan = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (id: string) => {
      await api.delete(`/api/workout-plans/${encodeURIComponent(id)}`);
    },
    onSuccess: () => qc.invalidateQueries({ queryKey: PLANS_KEY }),
  });
};
