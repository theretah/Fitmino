import type { BmiCategory, RecoveryLevel } from "./enums";
import type { WeightDeltaDTO } from "./WeightDelta";

/** Mirrors the API's DashboardSummaryDto (GET /api/dashboard/summary). */
export interface DashboardSummaryDTO {
  currentWeight: number;
  bodyFat: number | null;
  delta: WeightDeltaDTO;
  remainingKg: number;
  progressPercent: number;
  bmi: number;
  bmiCategory: BmiCategory;
  recoveryScore: number;
  recoveryLevel: RecoveryLevel;
  avgSleep: number;
  avgEnergy: number;
  totalChangeKg: number;
  logCount: number;
}
