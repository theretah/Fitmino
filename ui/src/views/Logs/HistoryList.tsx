import { Search, Trash2 } from "lucide-react";
import { useState } from "react";
import { useUI } from "../../components/UIProvider";
import { getErrorMessage } from "../../lib/errors";
import { SORENESS_BADGE, SORENESS_LABELS } from "../../lib/labels";
import { weightDiff } from "../../lib/metrics";
import { faDate, fa } from "../../lib/utils";
import { useDeleteLog, useLogs } from "../../services/logService";

export function HistoryList() {
  const { showToast, askConfirm } = useUI();
  const { data: logs = [], isLoading, isError } = useLogs();
  const deleteLog = useDeleteLog();
  const [query, setQuery] = useState("");
  const [filter, setFilter] = useState("all");

  const q = query.trim().toLowerCase();
  const items = logs.filter((l) => {
    if (filter !== "all" && l.soreness !== filter) return false;
    if (!q) return true;
    return (
      faDate(l.date).toLowerCase().includes(q) ||
      (l.notes || "").toLowerCase().includes(q) ||
      String(l.weight).includes(q)
    );
  });

  const del = async (id: string) => {
    if (!(await askConfirm("حذف رکورد", "این ثبت از تاریخچه شما حذف شود؟"))) return;
    try {
      await deleteLog.mutateAsync(id);
      showToast("رکورد حذف شد.", "info");
    } catch (error) {
      showToast(getErrorMessage(error), "error");
    }
  };

  return (
    <div className="lg:col-span-7 glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-6">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 mb-4">
        <div>
          <h3 className="text-sm sm:text-base font-extrabold text-white">
            تاریخچه ثبت‌شده‌ها
          </h3>
          <p className="text-xs text-slate-400 mt-0.5 tabular-nums">
            {fa(items.length)} رکورد
          </p>
        </div>
        <div className="flex items-center gap-2 w-full sm:w-auto">
          <div className="relative flex-1 sm:w-52">
            <input
              type="text"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder="جستجو تاریخ، یادداشت..."
              className="neon-input w-full rounded-2xl pr-9 pl-3 py-2 !text-xs"
            />
            <Search className="w-4 h-4 text-slate-400 absolute right-3 top-1/2 -translate-y-1/2 pointer-events-none" />
          </div>
          <select
            value={filter}
            onChange={(e) => setFilter(e.target.value)}
            className="neon-input rounded-2xl px-3 py-2 !text-xs shrink-0"
          >
            <option value="all">همه کوفتگی‌ها</option>
            <option value="Low">کوفتگی کم</option>
            <option value="Medium">کوفتگی متوسط</option>
            <option value="High">کوفتگی زیاد</option>
          </select>
        </div>
      </div>

      <div className="space-y-3 max-h-[660px] overflow-y-auto pl-1">
        {isLoading && (
          <div className="text-center py-10 text-xs text-slate-400">در حال دریافت...</div>
        )}
        {isError && (
          <div className="text-center py-10 text-xs text-rose-300">
            دریافت تاریخچه ناموفق بود.
          </div>
        )}
        {!isLoading && !isError && items.length === 0 && (
          <div className="text-center py-10 rounded-2xl border border-dashed border-white/10 text-xs text-slate-400">
            رکوردی برای نمایش وجود ندارد.
          </div>
        )}
        {items.map((l) => {
          const idx = logs.findIndex((x) => x.id === l.id);
          const d = weightDiff(l, logs[idx + 1]);
          return (
            <div
              key={l.id}
              className="p-3.5 sm:p-4 rounded-2xl bg-obsidian-950/70 border border-white/[0.07] hover:border-white/15 transition"
            >
              <div className="flex items-center justify-between gap-2 mb-2.5">
                <div className="flex flex-wrap items-center gap-2">
                  <span className="text-xs sm:text-sm font-extrabold text-white">
                    {faDate(l.date)}
                  </span>
                  {d !== null && (
                    <span
                      className={`px-2 py-0.5 rounded-lg text-[10px] font-extrabold tabular-nums ${
                        d < 0
                          ? "bg-emerald-500/15 text-emerald-300"
                          : "bg-amber-500/15 text-amber-300"
                      }`}
                    >
                      {d < 0 ? "▼" : "▲"} {fa(Math.abs(d).toFixed(1))} کیلو
                    </span>
                  )}
                </div>
                <button
                  type="button"
                  title="حذف"
                  onClick={() => del(l.id)}
                  className="w-8 h-8 rounded-xl bg-white/[0.04] hover:bg-rose-500/20 text-slate-400 hover:text-rose-300 flex items-center justify-center transition"
                >
                  <Trash2 className="w-4 h-4" />
                </button>
              </div>
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-2 text-xs">
                <div className="px-2.5 py-2 rounded-xl bg-white/[0.03]">
                  <span className="text-[10px] text-slate-400 block">وزن</span>
                  <span className="font-extrabold text-white tabular-nums">
                    {fa(Number(l.weight).toFixed(1))} کیلو
                  </span>
                </div>
                <div className="px-2.5 py-2 rounded-xl bg-white/[0.03]">
                  <span className="text-[10px] text-slate-400 block">خواب</span>
                  <span className="font-bold text-cyan-300 tabular-nums">
                    {fa(l.sleep)} ساعت
                  </span>
                </div>
                <div className="px-2.5 py-2 rounded-xl bg-white/[0.03]">
                  <span className="text-[10px] text-slate-400 block">
                    انرژی
                  </span>
                  <span className="font-bold text-emerald-300 tabular-nums">
                    {fa(l.energy)} / ۱۰
                  </span>
                </div>
                <div className="px-2.5 py-2 rounded-xl bg-white/[0.03]">
                  <span className="text-[10px] text-slate-400 block">
                    کوفتگی
                  </span>
                  <span
                    className={`inline-block px-2 py-0.5 mt-0.5 rounded-md text-[10px] font-bold border ${
                      SORENESS_BADGE[l.soreness]
                    }`}
                  >
                    {SORENESS_LABELS[l.soreness]}
                  </span>
                </div>
              </div>
              {(l.bodyFat || l.calories || l.protein) && (
                <div className="flex flex-wrap gap-1.5 mt-2.5 text-[10px] text-slate-400 tabular-nums">
                  {l.bodyFat ? (
                    <span className="px-2 py-0.5 rounded-lg bg-white/[0.04]">
                      چربی {fa(l.bodyFat)}٪
                    </span>
                  ) : null}
                  {l.calories ? (
                    <span className="px-2 py-0.5 rounded-lg bg-white/[0.04]">
                      کالری {fa(l.calories)}
                    </span>
                  ) : null}
                  {l.protein ? (
                    <span className="px-2 py-0.5 rounded-lg bg-white/[0.04]">
                      پروتئین {fa(l.protein)} گرم
                    </span>
                  ) : null}
                </div>
              )}
              {l.notes && (
                <p className="mt-2.5 text-xs text-slate-300 bg-white/[0.025] p-2.5 rounded-xl leading-relaxed">
                  {l.notes}
                </p>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
