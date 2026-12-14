import { Sparkles } from "lucide-react";
import { fa } from "../../lib/utils";
import { useTimer } from "../../components/TimerProvider";
import PlannerTab from "../../components/coach/PlannerTab";
import SavedPlansTab from "../../components/coach/SavedPlansTab";
import ChatTab from "../../components/coach/ChatTab";
import { useCoach, type CoachTab } from "../../hooks/useCoach";
import { useDeletePlan, useSavedPlans } from "../../services/workoutPlanService";
import type { User } from "../../types/entities/User";

const SUBS: { id: CoachTab; label: string }[] = [
  { id: "planner", label: "برنامه‌ساز" },
  { id: "saved", label: "ذخیره‌ها" },
  { id: "chat", label: "چت با مربی" },
];

interface CoachViewProps {
  user: User;
}

export default function CoachView({ user }: CoachViewProps) {
  const { openTimer } = useTimer();
  const coach = useCoach();
  const { data: savedPlans = [] } = useSavedPlans();
  const deletePlan = useDeletePlan();

  return (
    <section className="space-y-5 view-enter">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-3">
        <div>
          <span className="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-violet-500/20 text-violet-300 border border-violet-400/35 mb-1.5">
            <Sparkles className="w-3.5 h-3.5" />
            مربی هوشمند
          </span>
          <h2 className="text-xl sm:text-2xl font-black text-white">
            مربی تمرینی هوشمند فیت‌مینو
          </h2>
        </div>

        <div className="grid grid-cols-3 md:inline-flex p-1 rounded-2xl tab-shell gap-1">
          {SUBS.map((s) => (
            <button
              key={s.id}
              type="button"
              onClick={() => coach.setSub(s.id)}
              className={`min-h-[40px] px-3 sm:px-4 rounded-xl text-xs transition flex items-center justify-center gap-1 ${
                coach.sub === s.id
                  ? "font-extrabold bg-violet-500/25 text-white border border-violet-400/40"
                  : "font-bold text-slate-400 hover:text-white border border-transparent"
              }`}
            >
              <span>{s.label}</span>
              {s.id === "saved" && (
                <span className="px-1.5 py-0.5 rounded-md bg-white/10 text-[10px] tabular-nums">
                  {fa(savedPlans.length)}
                </span>
              )}
            </button>
          ))}
        </div>
      </div>

      {coach.sub === "planner" && (
        <PlannerTab coach={coach} openTimer={openTimer} />
      )}
      {coach.sub === "saved" && (
        <SavedPlansTab
          plans={savedPlans}
          onLoad={coach.loadPlan}
          onDelete={(id) => deletePlan.mutateAsync(id)}
        />
      )}
      {coach.sub === "chat" && (
        <ChatTab
          name={user.name}
          messages={coach.messages}
          busy={coach.chatBusy}
          loading={coach.messagesLoading}
          onSend={coach.sendChat}
        />
      )}
    </section>
  );
}
