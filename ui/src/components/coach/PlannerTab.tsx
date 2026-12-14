import { Loader2, Wand2 } from "lucide-react";
import { MUSCLE_OPTIONS, PLAN_DURATIONS, PLAN_GOALS } from "../../lib/constants";
import PlanResult from "./PlanResult";
import type { Coach } from "../../hooks/useCoach";


const pill = (active: boolean, tone: "cyan" | "emerald" | null) =>
  `min-h-[40px] rounded-xl text-xs border transition ${
    active
      ? `font-extrabold ${
          tone === "cyan"
            ? "border-cyan-400/50 bg-cyan-500/15 text-cyan-300"
            : "border-emerald-400/50 bg-emerald-500/15 text-emerald-300"
        }`
      : "font-bold border-white/10 bg-white/[0.03] text-slate-300"
  }`;

interface PlannerTabProps {
  coach: Coach;
  openTimer: (seconds?: number | null, label?: string | null, autoStart?: boolean) => void;
}

export default function PlannerTab({ coach, openTimer }: PlannerTabProps) {
  const {
    goal,
    setGoal,
    duration,
    setDuration,
    muscle,
    setMuscle,
    note,
    setNote,
    plan,
    generating,
  } = coach;

  return (
    <div className="space-y-5">
      <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-6 border border-violet-500/25 space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-bold text-slate-300 mb-2">
              هدف امروز
            </label>
            <div className="grid grid-cols-3 gap-1.5">
              {PLAN_GOALS.map((g) => (
                <button
                  key={g}
                  type="button"
                  onClick={() => setGoal(g)}
                  className={pill(goal === g, null)}
                >
                  {g}
                </button>
              ))}
            </div>
          </div>
          <div>
            <label className="block text-xs font-bold text-slate-300 mb-2">
              زمان تمرین
            </label>
            <div className="grid grid-cols-3 gap-1.5">
              {PLAN_DURATIONS.map((d) => (
                <button
                  key={d}
                  type="button"
                  onClick={() => setDuration(d)}
                  className={`${pill(duration === d, "cyan")} tabular-nums`}
                >
                  {new Intl.NumberFormat("fa-IR").format(d)} دقیقه
                </button>
              ))}
            </div>
          </div>
          <div>
            <label
              htmlFor="pref-muscle"
              className="block text-xs font-bold text-slate-300 mb-2"
            >
              گروه عضلانی
            </label>
            <select
              id="pref-muscle"
              value={muscle}
              onChange={(e) => setMuscle(e.target.value)}
              className="neon-input w-full min-h-[40px] rounded-xl px-3 py-2 !text-xs font-bold"
            >
              {MUSCLE_OPTIONS.map((o) => (
                <option key={o.value} value={o.value}>
                  {o.label}
                </option>
              ))}
            </select>
          </div>
        </div>

        <div className="flex flex-col sm:flex-row gap-2.5 pt-1">
          <input
            type="text"
            value={note}
            onChange={(e) => setNote(e.target.value)}
            placeholder="نکته دلخواه (مثلاً: کمی زانودرد دارم، تمرکز روی سرشانه...)"
            className="neon-input flex-1 rounded-2xl px-4 py-2.5"
          />
          <button
            type="button"
            onClick={coach.generate}
            disabled={generating}
            className="btn-ai min-h-[48px] px-6 rounded-2xl text-sm flex items-center justify-center gap-2 shrink-0"
          >
            <Wand2 className="w-4 h-4" />
            ساخت برنامه هوشمند امروز
          </button>
        </div>
      </div>

      {generating && (
        <div className="glass-card rounded-3xl p-5 border border-violet-500/30 space-y-4">
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-2xl bg-violet-500/20 flex items-center justify-center text-violet-300">
              <Loader2 className="w-5 h-5 animate-spin" />
            </div>
            <div>
              <h4 className="text-sm font-extrabold text-white">
                در حال تحلیل روند وزن، خواب و کوفتگی شما...
              </h4>
              <p className="text-xs text-slate-400">
                مربی هوشمند در حال چیدن حرکات، ست‌ها و تکرارهای دقیق است
              </p>
            </div>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
            {[0, 1, 2, 3].map((i) => (
              <div key={i} className="h-28 rounded-2xl skeleton-neon" />
            ))}
          </div>
        </div>
      )}

      {!generating && plan && (
        <PlanResult
          plan={plan}
          onSave={coach.saveCurrent}
          onToggleSet={coach.toggleSet}
          openTimer={openTimer}
        />
      )}
    </div>
  );
}
