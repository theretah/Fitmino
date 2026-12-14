import type { Equipment, Gender, TrainingLevel } from "../enums";

export interface User {
  id: string;
  username: string;
  name: string;
  age: number;
  gender: Gender;
  height: number; // cm
  weight: number; // kg, weight at sign-up
  targetWeight: number; // kg
  level: TrainingLevel;
  equipment: Equipment;
  weeklyDays: number;
}
