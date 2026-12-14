import { Scale, Target, Activity, Moon } from "lucide-react";
import type { LucideIcon } from "lucide-react";
import type { ReactNode } from "react";
import { BMI_STYLES } from "../../lib/labels";
import { fa } from "../../lib/utils";
import type { DashboardSummaryDTO } from "../../types/DashboardSummaryDTO";
import type { WeightDeltaDTO } from "../../types/WeightDelta";
import type { User } from "../../types/entities/User";

interface DeltaChipProps {
  delta?: WeightDeltaDTO;
}

function DeltaChip({ delta }: DeltaChipProps) {
  const base = "text-[10px] sm:text-[11px] px-2 py-0.5 rounded-lg tabular-nums";
  if (!delta)
    return (
      <span className={`${base} font-bold bg-white/5 text-slate-400`}>
        در انتظار ثبت
      </span>
    );
  if (delta.kind === "First")
    return (
      <span className={`${base} font-bold bg-cyan-500/15 text-cyan-300`}>
        اولین ثبت
      </span>
    );
  if (delta.kind === "Flat" || delta.diff === null)
    return (
      <span className={`${base} font-bold bg-white/5 text-slate-300`}>
        ثابت نسبت به قبل
      </span>
    );
  return (
    <span
      className={`${base} font-extrabold ${
        delta.good
          ? "bg-emerald-500/15 text-emerald-300"
          : "bg-amber-500/15 text-amber-300"
      }`}
    >
      {delta.diff < 0 ? "▼" : "▲"} {fa(Math.abs(delta.diff).toFixed(1))} کیلو
    </span>
  );
}

type CardTone = "emerald" | "cyan" | "violet" | "amber";

const TONES: Record<CardTone, string> = {
  emerald: "bg-emerald-500/15 border-emerald-400/30 text-emerald-400",
  cyan: "bg-cyan-500/15 border-cyan-400/30 text-cyan-400",
  violet: "bg-violet-500/15 border-violet-400/30 text-violet-400",
  amber: "bg-amber-500/15 border-amber-400/30 text-amber-400",
};

interface CardProps {
  title: string;
  icon: LucideIcon;
  tone: CardTone;
  children: ReactNode;
}

function Card({ title, icon: Icon, tone, children }: CardProps) {
  return (
    <div className="glass-card glass-hover rounded-2xl sm:rounded-3xl p-3.5 sm:p-5 overflow-hidden">
      <div className="flex items-center justify-between gap-2 mb-2.5">
        <span className="text-[11px] sm:text-xs font-semibold text-slate-400">
          {title}
        </span>
        <div
          className={`w-8 h-8 rounded-xl border flex items-center justify-center shrink-0 ${TONES[tone]}`}
        >
          <Icon className="w-4 h-4" />
        </div>
      </div>
      {children}
    </div>
  );
}

interface SummaryCardsProps {
  /** Null until the user has logged at least once. */
  summary: DashboardSummaryDTO | null | undefined;
  user: User;
}

export default function SummaryCards({ summary, user }: SummaryCardsProps) {
  const s = summary ?? null;
  const sleepText = s ? `خواب ${fa(s.avgSleep.toFixed(1))}س` : "خواب: --";
  const energyText = s ? `انرژی ${fa(s.avgEnergy.toFixed(1))}/۱۰` : "انرژی: --";
  const bmiStyle = s ? BMI_STYLES[s.bmiCategory] : null;

  return (
    <div className="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4">
      <Card title="وزن فعلی" icon={Scale} tone="emerald">
        <div className="flex items-baseline gap-1">
          <span className="text-2xl sm:text-3xl font-black text-white tabular-nums">
            {fa(s ? s.currentWeight : user.weight)}
          </span>
          <span className="text-[11px] text-slate-400">کیلوگرم</span>
        </div>
        <div className="mt-2.5 flex flex-wrap items-center justify-between gap-1">
          <DeltaChip delta={s?.delta} />
          <span className="text-[10px] text-slate-500 tabular-nums hidden sm:inline">
            {s?.bodyFat
              ? `چربی: ${fa(Number(s.bodyFat).toFixed(1))}٪`
              : "چربی: --٪"}
          </span>
        </div>
      </Card>

      <Card title="مسیر هدف" icon={Target} tone="cyan">
        <div className="flex items-baseline justify-between gap-1">
          <div className="flex items-baseline gap-1">
            <span className="text-2xl sm:text-3xl font-black text-white tabular-nums">
              {s ? fa(s.remainingKg.toFixed(1)) : "--"}
            </span>
            <span className="text-[11px] text-slate-400">مانده</span>
          </div>
          <span className="text-[10px] sm:text-xs font-bold text-cyan-300 tabular-nums">
            {fa(user.targetWeight)} کیلوگرم
          </span>
        </div>
        <div className="mt-2.5">
          <div className="flex justify-between text-[10px] mb-1">
            <span className="text-slate-400">پیشرفت</span>
            <span className="font-extrabold text-emerald-400 tabular-nums">
              {fa(s ? s.progressPercent : 0)}٪
            </span>
          </div>
          <div className="w-full h-1.5 rounded-full bg-white/10 overflow-hidden">
            <div
              className="h-full rounded-full bg-gradient-to-l from-emerald-400 to-cyan-400 shadow-[0_0_12px_rgba(0,245,160,0.85)] transition-all duration-700"
              style={{ width: `${s ? s.progressPercent : 0}%` }}
            />
          </div>
        </div>
      </Card>

      <Card title="شاخص BMI" icon={Activity} tone="violet">
        <div className="flex flex-wrap items-center gap-1.5">
          <span className="text-2xl sm:text-3xl font-black text-white tabular-nums">
            {s ? fa(s.bmi.toFixed(1)) : "--"}
          </span>
          {bmiStyle && (
            <span
              className={`text-[10px] font-extrabold px-2 py-0.5 rounded-full ${bmiStyle.cls}`}
            >
              {bmiStyle.label}
            </span>
          )}
        </div>
        <p className="mt-2.5 text-[10px] sm:text-[11px] text-slate-400 truncate tabular-nums">
          نرمال: ۱۸.۵ تا ۲۴.۹
        </p>
      </Card>

      <Card title="امتیاز ریکاوری" icon={Moon} tone="amber">
        <div className="flex items-baseline gap-1">
          <span className="text-2xl sm:text-3xl font-black text-white tabular-nums">
            {s ? fa(s.recoveryScore) : "--"}
          </span>
          <span className="text-[11px] text-slate-400">/۱۰۰</span>
        </div>
        <div className="mt-2.5 flex items-center justify-between text-[10px] sm:text-[11px] text-slate-400 tabular-nums">
          <span>{sleepText}</span>
          <span className="text-emerald-400 font-bold">{energyText}</span>
        </div>
      </Card>
    </div>
  );
}
