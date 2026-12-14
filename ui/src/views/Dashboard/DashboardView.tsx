import { useState } from "react";
import { BrainCircuit, History, Plus, Sparkles } from "lucide-react";
import SummaryCards from "./SummaryCards";
import WeightChart from "../../components/WeightChart";
import { useUI } from "../../components/UIProvider";
import { buildInsight, weightDiff } from "../../lib/metrics";
import { getErrorMessage } from "../../lib/errors";
import { fa, faDate, todayISO } from "../../lib/utils";
import { useDashboardSummary } from "../../services/dashboardService";
import { useLoadDemoLogs, useLogs } from "../../services/logService";
import type { User } from "../../types/entities/User";
import type { NavItemId } from "../../lib/nav";

const RANGES = [
  { id: "7", label: "۷ روز" },
  { id: "14", label: "۱۴ روز" },
  { id: "30", label: "۳۰ روز" },
  { id: "all", label: "همه" },
] as const;
const METRICS = [
  { id: "energy", label: "انرژی" },
  { id: "bodyFat", label: "درصد چربی" },
] as const;

const EMPTY_INSIGHT =
  "هنوز رکوردی ثبت نشده است. برای شروع، وضعیت روزانه خود را ثبت کنید.";

interface DashboardViewProps {
  user: User;
  onNavigate: (view: NavItemId) => void;
  onOpenCoach: () => void;
}
export default function DashboardView({
  user,
  onNavigate,
  onOpenCoach,
}: DashboardViewProps) {
  const { showToast } = useUI();
  const [range, setRange] = useState<"7" | "14" | "30" | "all">("14");
  const [metric, setMetric] = useState<"energy" | "bodyFat">("energy");

  const { data: logs = [] } = useLogs();
  const { data: summary } = useDashboardSummary();
  const loadDemo = useLoadDemoLogs();

  const logsLength = logs.length;
  const insight = summary ? buildInsight(summary) : null;

  const addDemoData = async () => {
    try {
      await loadDemo.mutateAsync();
    } catch (error) {
      showToast(getErrorMessage(error), "error");
    }
  };

  return (
    <section className="space-y-5 view-enter">
      {/* Greeting */}
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-3">
        <div>
          <div className="flex flex-wrap items-center gap-2 text-[11px] text-slate-400 mb-1">
            <span className="px-2.5 py-0.5 rounded-full bg-white/[0.05] border border-white/10">
              {faDate(todayISO(), true)}
            </span>
            <span className="text-emerald-400 font-bold tabular-nums">
              {fa(logsLength)} ثبت
            </span>
          </div>
          <h1 className="text-xl sm:text-3xl font-black text-white tracking-tight">
            سلام،{" "}
            <span className="text-transparent bg-clip-text bg-gradient-to-l from-emerald-300 via-cyan-300 to-violet-300">
              {user.name || "ورزشکار"}
            </span>
          </h1>
          <p className="text-xs sm:text-sm text-slate-400 mt-0.5">
            نمای زنده وضعیت بدن، روند وزن و تحلیل مربی هوش مصنوعی
          </p>
        </div>
        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={() => onNavigate("logs")}
            className="btn-neon min-h-[44px] px-4 sm:px-5 rounded-2xl text-xs sm:text-sm flex items-center justify-center gap-1.5 flex-1 sm:flex-initial"
          >
            <Plus className="w-4 h-4" />
            <span>ثبت وضعیت امروز</span>
          </button>
          <button
            type="button"
            onClick={onOpenCoach}
            className="btn-ai min-h-[44px] px-4 sm:px-5 rounded-2xl text-xs sm:text-sm flex items-center justify-center gap-1.5 flex-1 sm:flex-initial"
          >
            <Sparkles className="w-4 h-4" />
            <span>برنامه امروز</span>
          </button>
        </div>
      </div>

      <SummaryCards summary={summary} user={user} />

      {/* AI insight banner */}
      <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-violet-500/30 bg-gradient-to-l from-violet-600/15 via-obsidian-900/80 to-emerald-500/10">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-3.5">
          <div className="flex items-start gap-3">
            <div className="w-10 h-10 rounded-2xl bg-gradient-to-br from-violet-500/30 to-cyan-500/20 border border-violet-400/40 text-violet-300 flex items-center justify-center shrink-0">
              <BrainCircuit className="w-5 h-5" />
            </div>
            <div className="min-w-0">
              <div className="flex items-center gap-2">
                <span className="text-xs font-extrabold text-violet-300">
                  تحلیل سریع هوش مصنوعی
                </span>
                <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-emerald-500/15 text-emerald-300 border border-emerald-400/30">
                  زنده
                </span>
              </div>
              <p className="text-xs sm:text-sm text-slate-200 mt-1 leading-relaxed">
                {insight ?? EMPTY_INSIGHT}
              </p>
            </div>
          </div>
        </div>
      </div>

      {/* Chart + recent */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-5">
        <div className="lg:col-span-8 glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-6">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 mb-4">
            <div>
              <h2 className="text-sm sm:text-base font-extrabold text-white flex items-center gap-2">
                <span className="w-2.5 h-2.5 rounded-full bg-emerald-400 shadow-[0_0_10px_#00F5A0]" />
                نمودار روند وزن و شاخص مکمل
              </h2>
              <p className="text-[11px] text-slate-400 mt-0.5">
                پایش دقیق تغییرات در بازه زمانی انتخابی
              </p>
            </div>
            <div className="flex flex-wrap items-center gap-2">
              <div className="inline-flex p-1 rounded-xl bg-obsidian-950/90 border border-white/10 text-[11px]">
                {METRICS.map((m) => (
                  <button
                    key={m.id}
                    type="button"
                    onClick={() => setMetric(m.id)}
                    className={`px-2.5 py-1 rounded-lg font-bold transition ${
                      metric === m.id
                        ? "bg-cyan-500/20 text-cyan-300"
                        : "text-slate-400 hover:text-white"
                    }`}
                  >
                    {m.label}
                  </button>
                ))}
              </div>
              <div className="inline-flex p-1 rounded-xl bg-obsidian-950/90 border border-white/10 text-[11px]">
                {RANGES.map((r) => (
                  <button
                    key={r.id}
                    type="button"
                    onClick={() => setRange(r.id)}
                    className={`px-2 py-1 rounded-lg font-bold transition ${
                      range === r.id
                        ? "bg-emerald-500/20 text-emerald-300"
                        : "text-slate-400 hover:text-white"
                    }`}
                  >
                    {r.label}
                  </button>
                ))}
              </div>
            </div>
          </div>
          <WeightChart logs={logs} range={range} metric={metric} />
          {logsLength === 0 && (
            <button
              type="button"
              onClick={addDemoData}
              disabled={loadDemo.isPending}
              className="mt-3 text-xs font-bold text-cyan-300 hover:text-cyan-200 transition disabled:opacity-50"
            >
              بارگذاری داده نمونه (۱۴ روز)
            </button>
          )}
        </div>

        <div className="lg:col-span-4 glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 flex flex-col">
          <div className="flex items-center justify-between mb-3.5">
            <h3 className="text-sm font-extrabold text-white flex items-center gap-2">
              <History className="w-4 h-4 text-cyan-400" />
              آخرین ثبت‌ها
            </h3>
            <button
              type="button"
              onClick={() => onNavigate("logs")}
              className="text-xs font-bold text-cyan-300 hover:text-cyan-200 transition"
            >
              مشاهده همه
            </button>
          </div>
          <div className="space-y-2.5 flex-1">
            {logs.length === 0 && (
              <div className="text-center py-8 text-xs text-slate-500">
                هنوز رکوردی ثبت نشده است.
              </div>
            )}
            {logs.slice(0, 4).map((l, idx) => {
              const d = weightDiff(l, logs[idx + 1]);
              return (
                <div
                  key={l.id}
                  className="flex items-center justify-between p-3 rounded-2xl bg-obsidian-950/65 border border-white/[0.06]"
                >
                  <div className="min-w-0">
                    <div className="text-xs font-bold text-white truncate">
                      {faDate(l.date)}
                    </div>
                    <div className="text-[11px] text-slate-400 mt-0.5 tabular-nums">
                      خواب {fa(l.sleep)}س • انرژی {fa(l.energy)}/۱۰
                    </div>
                  </div>
                  <div className="text-left shrink-0">
                    <div className="text-sm font-black text-white tabular-nums">
                      {fa(Number(l.weight).toFixed(1))}{" "}
                      <span className="text-[10px] font-normal text-slate-400">
                        کیلو
                      </span>
                    </div>
                    {d === null ? (
                      <span className="text-[10px] text-slate-500">—</span>
                    ) : (
                      <span
                        className={`text-[11px] font-extrabold tabular-nums ${
                          d < 0 ? "text-emerald-400" : "text-amber-400"
                        }`}
                      >
                        {d < 0 ? "▼" : "▲"} {fa(Math.abs(d).toFixed(1))}
                      </span>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      </div>
    </section>
  );
}
