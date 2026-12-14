import type { Soreness } from "../enums";

export interface LogDTO {
  id: string;
  date: string;
  weight: number;
  bodyFat: number | null;
  sleep: number;
  energy: number;
  soreness: Soreness;
  calories: number;
  protein: number;
  notes: string | null;
  createdAtUtc: string;
}
