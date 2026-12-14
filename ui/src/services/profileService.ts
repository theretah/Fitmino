import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import type { ProfileCalculations, UpdateProfileRequest } from "../types/Profile";
import { api } from "./api";
import { CALCULATIONS_KEY, SUMMARY_KEY } from "./logService";

export const useProfileCalculations = () =>
  useQuery({
    queryKey: CALCULATIONS_KEY,
    queryFn: async () =>
      (await api.get<ProfileCalculations>("/api/profile/calculations")).data,
  });

export const useUpdateProfile = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (request: UpdateProfileRequest) =>
      (await api.put("/api/profile", request)).data,
    onSuccess: () =>
      Promise.all([
        qc.invalidateQueries({ queryKey: ["me"] }),
        qc.invalidateQueries({ queryKey: CALCULATIONS_KEY }),
        qc.invalidateQueries({ queryKey: SUMMARY_KEY }),
      ]),
  });
};
