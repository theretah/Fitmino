import { fa, faDate } from '../../lib/utils';
import { getErrorMessage } from '../../lib/errors';
import { useUI } from '../UIProvider';
import type { SavedWorkoutPlan, GeneratedWorkoutPlan } from '../../types/entities/WorkoutPlan';

interface SavedPlansTabProps {
  plans: SavedWorkoutPlan[];
  onLoad: (plan: GeneratedWorkoutPlan & { id: string }) => void;
  onDelete: (id: string) => Promise<unknown>;
}

export default function SavedPlansTab({ plans, onLoad, onDelete }: SavedPlansTabProps) {
  const { askConfirm, showToast } = useUI();

  if (!plans.length) {
    return (
      <div className="glass-card rounded-3xl p-8 text-center border border-dashed border-white/10 text-xs text-slate-400">
        هنوز برنامه‌ای ذخیره نکرده‌اید.
      </div>
    );
  }

  const del = async (id: string): Promise<void> => {
    if (!(await askConfirm('حذف برنامه', 'این برنامه تمرینی حذف شود؟'))) return;
    try {
      await onDelete(id);
      showToast('برنامه حذف شد.', 'info');
    } catch (error) {
      showToast(getErrorMessage(error), 'error');
    }
  };

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      {plans.map((p) => (
        <div key={p.id} className="glass-card glass-hover rounded-2xl sm:rounded-3xl p-4 sm:p-5 flex flex-col justify-between gap-3">
          <div>
            <div className="flex items-center justify-between text-[11px] mb-2">
              <span className="px-2.5 py-0.5 rounded-full font-bold bg-violet-500/20 text-violet-300">{p.focusArea}</span>
              <span className="text-slate-400">{faDate(p.savedDate)}</span>
            </div>
            <h4 className="text-sm sm:text-base font-extrabold text-white">{p.planTitle}</h4>
            <p className="text-xs text-slate-400 mt-1.5 line-clamp-2">{p.trendAnalysis || ''}</p>
            <div className="flex gap-3 mt-2.5 text-[11px] text-slate-300 tabular-nums">
              <span>{fa((p.exercises || []).length)} حرکت</span>
              <span>{fa(p.durationMinutes || 45)} دقیقه</span>
            </div>
          </div>
          <div className="flex gap-2 pt-2 border-t border-white/[0.06]">
            <button type="button" onClick={() => onLoad(p)} className="flex-1 min-h-[40px] rounded-xl text-xs font-extrabold bg-emerald-500/15 hover:bg-emerald-500/25 text-emerald-300 border border-emerald-400/35 transition">
              اجرا و مشاهده
            </button>
            <button type="button" onClick={() => del(p.id)} className="min-h-[40px] px-3 rounded-xl text-xs font-bold bg-white/5 hover:bg-rose-500/20 text-slate-400 hover:text-rose-300 transition">
              حذف
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}
