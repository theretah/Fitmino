import type { Equipment, Gender, TrainingLevel } from "./enums";

export interface RegisterRequest {
  username: string;
  password: string;
  name: string;
  age: number;
  gender: Gender;
  height: number;
  weight: number;
  targetWeight: number;
  weeklyDays: number;
  trainingLevel: TrainingLevel;
  equipment: Equipment;
}
