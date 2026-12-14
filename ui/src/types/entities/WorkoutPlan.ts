export interface Exercise {
  name: string;
  muscle: string;
  sets: number;
  reps: string;
  restSeconds: number;
  /** Perceived effort on a 1-10 scale, e.g. "7-8". */
  intensity: string;
  tip: string;
}

export interface Nutrition {
  calories: string;
  protein: string;
  recovery: string;
  advice: string;
}

/** A plan as returned by POST /api/workout-plans/generate and accepted by POST /api/workout-plans. */
export interface GeneratedWorkoutPlan {
  planTitle: string;
  focusArea: string;
  durationMinutes: number;
  readinessScore: number;
  trendAnalysis: string;
  warmup: string;
  nutrition: Nutrition;
  exercises: Exercise[];
}

/** A saved plan (GET /api/workout-plans). */
export interface SavedWorkoutPlan extends GeneratedWorkoutPlan {
  id: string;
  savedDate: string;
  createdAtUtc: string;
}

/** A plan on screen: the API plan plus per-exercise set checkboxes that only live in the browser. */
export type ActiveExercise = Exercise & { doneSets: boolean[] };
export type ActivePlan = Omit<GeneratedWorkoutPlan, "exercises"> & {
  id?: string;
  exercises: ActiveExercise[];
};

export interface GeneratePlanRequest {
  goal: string;
  durationMinutes: number;
  muscle: string;
  note: string | null;
}
