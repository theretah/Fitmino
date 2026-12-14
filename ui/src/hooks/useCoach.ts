import { useCallback, useMemo, useState } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { useUI } from "../components/UIProvider";
import { MUSCLE_OPTIONS, PLAN_GOALS } from "../lib/constants";
import { getErrorMessage } from "../lib/errors";
import {
  COACH_MESSAGES_KEY,
  useCoachChat,
  useCoachMessages,
} from "../services/coachService";
import { useGeneratePlan, useSavePlan } from "../services/workoutPlanService";
import type {
  ActivePlan,
  GeneratedWorkoutPlan,
} from "../types/entities/WorkoutPlan";

export type CoachTab = "planner" | "saved" | "chat";

export const MAX_CHAT_TEXT = 2000;

const withProgress = (
  plan: GeneratedWorkoutPlan & { id?: string }
): ActivePlan => ({
  ...plan,
  exercises: plan.exercises.map((e) => ({
    ...e,
    doneSets: Array.from({ length: e.sets }, () => false),
  })),
});

export function useCoach() {
  const { showToast } = useUI();
  const generateMutation = useGeneratePlan();
  const saveMutation = useSavePlan();
  const chatMutation = useCoachChat();
  const messagesQuery = useCoachMessages();
  const queryClient = useQueryClient();

  const [sub, setSub] = useState<CoachTab>("planner");
  const [goal, setGoal] = useState(PLAN_GOALS[1]);
  const [duration, setDuration] = useState(45);
  const [muscle, setMuscle] = useState(MUSCLE_OPTIONS[0].value);
  const [note, setNote] = useState("");
  const [plan, setPlan] = useState<ActivePlan | null>(null);
  const messages = useMemo(
    () =>
      (messagesQuery.data ?? []).map((m) => ({
        id: m.id,
        role: m.role,
        text: m.content,
        createdAtUtc: m.createdAtUtc,
      })),
    [messagesQuery.data]
  );

  const generate = useCallback(async () => {
    setPlan(null);
    try {
      const generated = await generateMutation.mutateAsync({
        goal,
        durationMinutes: duration,
        muscle,
        note: note.trim() || null,
      });
      setPlan(withProgress(generated));
    } catch (error) {
      showToast(getErrorMessage(error), "error");
    }
  }, [generateMutation, goal, duration, muscle, note, showToast]);

  const toggleSet = useCallback((exerciseIndex: number, setIndex: number) => {
    setPlan((current) =>
      current
        ? {
            ...current,
            exercises: current.exercises.map((e, i) =>
              i === exerciseIndex
                ? {
                    ...e,
                    doneSets: e.doneSets.map((done, j) =>
                      j === setIndex ? !done : done
                    ),
                  }
                : e
            ),
          }
        : current
    );
  }, []);

  const saveCurrent = useCallback(async () => {
    if (!plan) return;
    if (plan.id) {
      showToast("این برنامه قبلاً ذخیره شده است.", "info");
      return;
    }
    try {
      const { exercises, id: _id, ...rest } = plan;
      const saved = await saveMutation.mutateAsync({
        ...rest,
        exercises: exercises.map(
          ({ doneSets: _done, ...exercise }) => exercise
        ),
      });
      setPlan((current) => (current ? { ...current, id: saved.id } : current));
      showToast("برنامه ذخیره شد.", "success");
    } catch (error) {
      showToast(getErrorMessage(error), "error");
    }
  }, [plan, saveMutation, showToast]);

  const loadPlan = useCallback(
    (saved: GeneratedWorkoutPlan & { id: string }) => {
      setPlan(withProgress(saved));
      setSub("planner");
    },
    []
  );

  const sendChat = useCallback(
    async (text: string) => {
      const trimmed = text.trim().slice(0, MAX_CHAT_TEXT);
      if (!trimmed || chatMutation.isPending) return;

      try {
        await chatMutation.mutateAsync(trimmed);
        await queryClient.invalidateQueries({ queryKey: COACH_MESSAGES_KEY });
      } catch (error) {
        showToast(getErrorMessage(error), "error");
      }
    },
    [chatMutation, queryClient, showToast]
  );

  return {
    sub,
    setSub,
    goal,
    setGoal,
    duration,
    setDuration,
    muscle,
    setMuscle,
    note,
    setNote,
    plan,
    generating: generateMutation.isPending,
    generate,
    toggleSet,
    saveCurrent,
    loadPlan,
    messages,
    messagesLoading: messagesQuery.isLoading,
    chatBusy: chatMutation.isPending,
    sendChat,
  };
}

export type Coach = ReturnType<typeof useCoach>;
