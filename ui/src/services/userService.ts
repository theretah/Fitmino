import axios from "axios";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import type { User } from "../types/entities/User";
import type { LoginRequest } from "../types/LoginRequest";
import type { LoginResponse } from "../types/LoginResponse";
import type { RegisterRequest } from "../types/RegisterRequest";
import { api, resetCsrfToken } from "./api";

export const useGetUser = () =>
  useQuery({
    queryKey: ["me"],
    queryFn: async (): Promise<User | null> => {
      try {
        return (await api.get<User>("/api/user/me")).data;
      } catch (error) {
        if (axios.isAxiosError(error) && error.response?.status === 401)
          return null;
        throw error;
      }
    },
    retry: false,
    staleTime: Infinity,
    refetchOnWindowFocus: false,
    refetchOnReconnect: false,
  });

export const useLogin = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (data: LoginRequest) =>
      (await api.post<LoginResponse>("/api/user/login", data)).data,
    onSuccess: (data) => {
      resetCsrfToken();
      qc.setQueryData(["me"], data.user);
    },
  });
};

export const useRegister = () =>
  useMutation({
    mutationFn: async (request: RegisterRequest) =>
      (await api.post<User>("/api/user/register", request)).data,
  });

export const useLogout = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async () => {
      await api.delete("/api/user/logout");
    },
    onSettled: () => {
      resetCsrfToken();
      qc.clear();
      qc.setQueryData(["me"], null);
    },
  });
};
