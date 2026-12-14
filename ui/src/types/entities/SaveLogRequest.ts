import type { Soreness } from "../enums";

/** Body of POST /api/logs and PUT /api/logs/{id}. */

export interface SaveLogRequest {
  date: string;
  weight: number;
  bodyFat: number | null;
  sleep: number;
  energy: number;
  soreness: Soreness;
  calories: number;
  protein: number;
  notes: string | null;
}
