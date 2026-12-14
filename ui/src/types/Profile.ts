import type { Equipment, Gender, TrainingLevel } from "./enums";

/** Body of PUT /api/profile. */
export interface UpdateProfileRequest {
  name: string;
  age: number;
  gender: Gender;
  height: number;
  weight: number;
  targetWeight: number;
  level: TrainingLevel;
  equipment: Equipment;
  weeklyDays: number;
}

/** GET /api/profile/calculations */
export interface ProfileCalculations {
  healthyMinWeight: number;
  healthyMaxWeight: number;
  restingCalories: number;
  maintenanceCalories: number;
  proteinLowGrams: number;
  proteinHighGrams: number;
}
