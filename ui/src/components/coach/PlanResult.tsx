import {
  BookmarkPlus,
  Timer as TimerIcon,
  TrendingUp,
  Utensils,
} from "lucide-react";
import { fa } from "../../lib/utils";
import type { ActivePlan } from "../../types/entities/WorkoutPlan";

interface PlanResultProps {
  plan: ActivePlan;
  onSave: () => void | Promise<void>;
  onToggleSet: (exerciseIndex: number, setIndex: number) => void;
  openTimer: (
    seconds?: number | null,
    label?: string | null,
    autoStart?: boolean
  ) => void;
}

export default function PlanResult({
  plan,
  onSave,
  onToggleSet,
  openTimer,
}: PlanResultProps) {
  const n = plan.nutrition;
  const exs = plan.exercises;
  const total = exs.reduce((s, e) => s + e.doneSets.length, 0);
  const done = exs.reduce((s, e) => s + e.doneSets.filter(Boolean).length, 0);
  const pct = total ? Math.round((done / total) * 100) : 0;

  return (
    <div className="space-y-5 view-enter">
      {/* Banner */}
      <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-emerald-400/30 flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <div className="flex flex-wrap items-center gap-1.5 mb-1.5">
            <span className="px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-emerald-500/15 text-emerald-300 border border-emerald-400/30">
              {plan.focusArea || "تمرین"}
            </span>
            <span className="px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-cyan-500/15 text-cyan-300 border border-cyan-400/30 tabular-nums">
              {fa(plan.durationMinutes || 45)} دقیقه
            </span>
            <span className="px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-violet-500/20 text-violet-300 border border-violet-400/35 tabular-nums">
              آمادگی: {fa(plan.readinessScore || 80)}٪
            </span>
          </div>
          <h3 className="text-lg sm:text-xl font-black text-white">
            {plan.planTitle || "برنامه اختصاصی شما"}
          </h3>
        </div>
        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={() => openTimer()}
            className="min-h-[42px] px-3.5 rounded-2xl text-xs font-bold bg-cyan-500/15 hover:bg-cyan-500/25 border border-cyan-400/35 text-cyan-300 flex items-center gap-1.5 transition"
          >
            <TimerIcon className="w-4 h-4" />
            تایمر استراحت
          </button>
          {/* <button
            type="button"
            onClick={onSave}
            className="btn-neon min-h-[42px] px-4 rounded-2xl text-xs flex items-center gap-1.5"
          >
            <BookmarkPlus className="w-4 h-4" />
            ذخیره برنامه
          </button> */}
        </div>
      </div>

      {/* Analysis + nutrition */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-violet-500/20">
          <h4 className="text-xs font-extrabold text-violet-300 flex items-center gap-1.5 mb-2">
            <TrendingUp className="w-4 h-4" />
            تحلیل روند بدنی شما
          </h4>
          <p className="text-xs sm:text-sm text-slate-200 leading-7">
            {plan.trendAnalysis}
          </p>
          <div className="mt-3 p-3 rounded-2xl bg-obsidian-950/70 border border-white/[0.06]">
            <span className="text-[11px] font-extrabold text-amber-400 block mb-1">
              گرم‌کردن پیشنهادی:
            </span>
            <p className="text-xs text-slate-300 leading-6">{plan.warmup}</p>
          </div>
        </div>
        <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-emerald-500/20">
          <h4 className="text-xs font-extrabold text-emerald-300 flex items-center gap-1.5 mb-2.5">
            <Utensils className="w-4 h-4" />
            توصیه تغذیه و ریکاوری امروز
          </h4>
          <div className="grid grid-cols-3 gap-2 mb-3">
            {[
              ["کالری", n.calories || "۲۲۰۰", "text-white"],
              ["پروتئین", n.protein || "۱۶۰ گرم", "text-emerald-300"],
              ["خواب و آب", n.recovery || "۸س / ۳ل", "text-cyan-300"],
            ].map(([label, value, cls]) => (
              <div
                key={label}
                className="p-2.5 rounded-xl bg-obsidian-950/70 border border-white/[0.06] text-center"
              >
                <span className="text-[10px] text-slate-400 block">
                  {label}
                </span>
                <span
                  className={`text-xs sm:text-sm font-extrabold tabular-nums ${cls}`}
                >
                  {fa(value)}
                </span>
              </div>
            ))}
          </div>
          <p className="text-xs sm:text-sm text-slate-200 leading-7">
            {n.advice}
          </p>
        </div>
      </div>

      {/* Live progress */}
      <div className="glass-card rounded-2xl p-4">
        <div className="flex items-center justify-between text-xs mb-2">
          <span className="font-extrabold text-white">پیشرفت زنده تمرین</span>
          <span className="font-extrabold text-emerald-400 tabular-nums">
            {fa(done)} از {fa(total)} ست ({fa(pct)}٪)
          </span>
        </div>
        <div className="w-full h-2.5 rounded-full bg-white/10 overflow-hidden">
          <div
            className="h-full rounded-full bg-gradient-to-l from-emerald-400 to-cyan-400 shadow-[0_0_14px_rgba(0,245,160,0.85)] transition-all duration-300"
            style={{ width: `${pct}%` }}
          />
        </div>
      </div>

      {/* Exercises */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {exs.map((ex, ei) => {
          const allDone = ex.doneSets.every(Boolean);
          return (
            <div
              key={ei}
              className={`glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border transition ${
                allDone
                  ? "border-emerald-400/50 bg-emerald-500/[0.04]"
                  : "border-white/[0.08]"
              }`}
            >
              <div className="flex items-start justify-between gap-2 mb-3">
                <div>
                  <span className="inline-block px-2 py-0.5 rounded-full text-[10px] font-bold bg-cyan-500/15 text-cyan-300 border border-cyan-400/30 mb-1">
                    {ex.muscle}
                  </span>
                  <h5 className="text-sm sm:text-base font-extrabold text-white">
                    {fa(ei + 1)}. {ex.name}
                  </h5>
                </div>
                <button
                  type="button"
                  onClick={() =>
                    openTimer(ex.restSeconds, `استراحت پس از ${ex.name}`, true)
                  }
                  className="shrink-0 px-2.5 py-1.5 rounded-xl bg-cyan-500/15 hover:bg-cyan-500/25 border border-cyan-400/35 text-cyan-300 text-[11px] font-bold flex items-center gap-1 tabular-nums transition"
                >
                  <TimerIcon className="w-3.5 h-3.5" />
                  {fa(ex.restSeconds)}ث
                </button>
              </div>
              <div className="grid grid-cols-3 gap-2 mb-3 text-center">
                <div className="p-2 rounded-xl bg-obsidian-950/70">
                  <span className="text-[10px] text-slate-400 block">ست</span>
                  <span className="text-sm font-black text-white tabular-nums">
                    {fa(ex.sets)}
                  </span>
                </div>
                <div className="p-2 rounded-xl bg-obsidian-950/70">
                  <span className="text-[10px] text-slate-400 block">
                    تکرار
                  </span>
                  <span className="text-sm font-black text-emerald-300 tabular-nums">
                    {fa(ex.reps)}
                  </span>
                </div>
                <div className="p-2 rounded-xl bg-obsidian-950/70">
                  <span className="text-[10px] text-slate-400 block">شدت</span>
                  <span className="text-xs font-extrabold text-violet-300 tabular-nums">
                    {fa(ex.intensity)}
                  </span>
                </div>
              </div>
              <p className="text-xs text-slate-300 bg-white/[0.025] p-2.5 rounded-xl leading-relaxed mb-3">
                <span className="text-amber-400 font-bold">نکته: </span>
                {ex.tip}
              </p>
              <div className="flex flex-wrap gap-1.5">
                {ex.doneSets.map((isDone, si) => (
                  <button
                    key={si}
                    type="button"
                    onClick={() => onToggleSet(ei, si)}
                    className={`min-h-[38px] flex-1 min-w-[54px] px-2 rounded-xl text-xs font-extrabold border transition flex items-center justify-center gap-1 ${
                      isDone
                        ? "bg-emerald-500/20 border-emerald-400/60 text-emerald-300 shadow-[0_0_12px_-3px_rgba(0,245,160,0.6)]"
                        : "bg-obsidian-950/75 border-white/10 text-slate-400 hover:text-white"
                    }`}
                  >
                    <span>{isDone ? "✓" : "○"}</span>
                    <span>ست {fa(si + 1)}</span>
                  </button>
                ))}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
