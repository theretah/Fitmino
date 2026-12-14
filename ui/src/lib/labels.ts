import type {
  BmiCategory,
  Equipment,
  Gender,
  Soreness,
  TrainingLevel,
} from "../types/enums";

export const SORENESS_LABELS: Record<Soreness, string> = {
  Low: "کم",
  Medium: "متوسط",
  High: "زیاد",
};

export const SORENESS_BADGE: Record<Soreness, string> = {
  High: "bg-rose-500/15 text-rose-300 border-rose-400/30",
  Medium: "bg-amber-500/15 text-amber-300 border-amber-400/30",
  Low: "bg-emerald-500/15 text-emerald-300 border-emerald-400/30",
};

export const GENDER_LABELS: Record<Gender, string> = { Male: "مرد", Female: "زن" };

export const LEVEL_LABELS: Record<TrainingLevel, string> = {
  Beginner: "مبتدی",
  Intermediate: "متوسط",
  Advanced: "حرفه‌ای",
};

export const EQUIPMENT_LABELS: Record<Equipment, string> = {
  FullGym: "باشگاه کامل",
  HomeDumbbells: "دمبل در خانه",
  BodyweightOnly: "وزن بدن",
};

export const BMI_STYLES: Record<BmiCategory, { label: string; cls: string }> = {
  Underweight: {
    label: "کمبود وزن",
    cls: "bg-cyan-500/15 text-cyan-300 border border-cyan-400/30",
  },
  Normal: {
    label: "نرمال",
    cls: "bg-emerald-500/15 text-emerald-300 border border-emerald-400/30",
  },
  Overweight: {
    label: "اضافه‌وزن",
    cls: "bg-amber-500/15 text-amber-300 border border-amber-400/30",
  },
  Obese: {
    label: "چاقی",
    cls: "bg-rose-500/15 text-rose-300 border border-rose-400/30",
  },
};
