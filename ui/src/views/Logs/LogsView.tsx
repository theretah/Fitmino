import { HistoryList } from "./HistoryList";
import { LogForm } from "./LogForm";

export default function LogsView() {
  return (
    <section className="space-y-5 view-enter">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div>
          <h2 className="text-xl sm:text-2xl font-black text-white">
            ثبت وضعیت روزانه و تاریخچه
          </h2>
          <p className="text-xs sm:text-sm text-slate-400 mt-0.5">
            داده‌های دقیق روزانه، دقت برنامه تمرینی هوش مصنوعی را چند برابر
            می‌کند.
          </p>
        </div>
      </div>
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-5 items-start">
        <LogForm />
        <HistoryList />
      </div>
    </section>
  );
}
