import { CheckCircle2 } from "lucide-react";
import { useForm } from "react-hook-form";
import { useUI } from "../../components/UIProvider";
import { getErrorMessage } from "../../lib/errors";
import { fa, faDate } from "../../lib/utils";
import { useAddLog } from "../../services/logService";
import type { Soreness } from "../../types/enums";

interface LogFormValues {
  date: string;
  weight: number | null;
  bodyFat: number | null;
  sleep: number;
  energy: number;
  soreness: Soreness;
  calories: number | null;
  protein: number | null;
  notes: string;
}

const today = () => {
  const date = new Date();
  const offset = date.getTimezoneOffset();
  return new Date(date.getTime() - offset * 60_000).toISOString().slice(0, 10);
};

const energyString = [
  "خیلی خسته",
  "خسته",
  "کم‌انرژی",
  "بی‌حال",
  "معمولی",
  "خوب",
  "پرانرژی",
  "سرحال",
  "عالی",
  "فول انرژی",
];

const SORENESS_OPTIONS: { value: Soreness; text: string; active: string }[] = [
  {
    value: "Low",
    text: "کم",
    active: "border-emerald-400/50 bg-emerald-500/15 text-emerald-300",
  },
  {
    value: "Medium",
    text: "متوسط",
    active: "border-amber-400/50 bg-amber-500/15 text-amber-300",
  },
  {
    value: "High",
    text: "زیاد",
    active: "border-rose-400/50 bg-rose-500/15 text-rose-300",
  },
];

const emptyToNull = (value: unknown) =>
  value === "" || value === null || value === undefined ? null : Number(value);

export function LogForm() {
  const { showToast } = useUI();
  const addLog = useAddLog();

  const {
    register,
    handleSubmit,
    setValue,
    watch,
    reset,
    formState: { errors },
  } = useForm<LogFormValues>({
    defaultValues: {
      date: today(),
      weight: null,
      bodyFat: null,
      sleep: 7.5,
      energy: 5,
      soreness: "Low",
      calories: null,
      protein: null,
      notes: "",
    },
  });

  const soreness = watch("soreness");
  const energy = watch("energy");

  const onSubmit = async (values: LogFormValues) => {
    if (addLog.isPending) return;

    try {
      await addLog.mutateAsync({
        date: values.date,
        weight: values.weight as number,
        bodyFat: values.bodyFat,
        sleep: values.sleep,
        energy: values.energy,
        soreness: values.soreness,
        calories: values.calories ?? 0,
        protein: values.protein ?? 0,
        notes: values.notes.trim() || null,
      });
      showToast("رکورد ذخیره شد.", "success");
      reset({
        ...values,
        weight: null,
        bodyFat: null,
        calories: null,
        protein: null,
        notes: "",
      });
    } catch (error) {
      showToast(getErrorMessage(error), "error");
    }
  };

  const label = "block text-xs font-semibold text-slate-300 mb-1.5";
  const input = "neon-input w-full rounded-2xl px-3 py-2.5 tabular-nums";

  return (
    <div className="lg:col-span-5 glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-6">
      <div className="flex items-center justify-between mb-4">
        <h3 className="text-sm sm:text-base font-extrabold text-white flex items-center gap-2">
          <span className="w-2 h-2 rounded-full bg-emerald-400" />
          ثبت رکورد جدید
        </h3>
        <span className="text-xs font-bold text-cyan-300">
          {faDate(today())}
        </span>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label htmlFor="f-date" className={label}>
              تاریخ
            </label>
            <input
              id="f-date"
              type="date"
              required
              max={today()}
              {...register("date", { required: true })}
              className={input}
            />
          </div>

          <div>
            <label htmlFor="f-weight" className={label}>
              وزن (کیلوگرم) *
            </label>
            <input
              id="f-weight"
              type="number"
              step="0.1"
              min="30"
              max="250"
              required
              placeholder="وزن امروز"
              {...register("weight", {
                valueAsNumber: true,
                required: "وزن الزامی است.",
                min: { value: 30, message: "حداقل وزن ۳۰ کیلوگرم است." },
                max: { value: 250, message: "حداکثر وزن ۲۵۰ کیلوگرم است." },
                validate: (value) =>
                  Number.isFinite(value) || "وزن معتبر وارد کنید.",
              })}
              className={input}
            />
            {errors.weight && (
              <p className="text-xs text-rose-400 mt-1">
                {errors.weight.message}
              </p>
            )}
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label htmlFor="f-bodyfat" className={label}>
              درصد چربی (اختیاری)
            </label>
            <input
              id="f-bodyfat"
              type="number"
              step="0.1"
              min="3"
              max="60"
              placeholder="18.5"
              {...register("bodyFat", { setValueAs: emptyToNull })}
              className={input}
            />
          </div>

          <div>
            <label htmlFor="f-sleep" className={label}>
              ساعت خواب *
            </label>
            <input
              id="f-sleep"
              type="number"
              step="0.5"
              min="0"
              max="20"
              required
              {...register("sleep", {
                valueAsNumber: true,
                min: 0,
                max: 20,
              })}
              className={input}
            />
          </div>
        </div>

        <div className="p-3.5 rounded-2xl bg-obsidian-950/70 border border-white/[0.08]">
          <div className="flex items-center justify-between mb-2">
            <label
              htmlFor="f-energy"
              className="text-xs font-bold text-slate-200"
            >
              سطح انرژی (۱ تا ۱۰)
            </label>
            <span className="text-xs font-extrabold text-emerald-400 tabular-nums">
              {fa(energy)} / ۱۰ - {energyString[energy - 1]}
            </span>
          </div>
          <input
            id="f-energy"
            type="range"
            min="1"
            max="10"
            {...register("energy", { valueAsNumber: true })}
            className="neon-slider"
          />
        </div>

        <div>
          <label className={label}>کوفتگی عضلانی</label>
          <div className="grid grid-cols-3 gap-2">
            {SORENESS_OPTIONS.map(({ value, active, text }) => (
              <button
                key={value}
                type="button"
                onClick={() =>
                  setValue("soreness", value, { shouldDirty: true })
                }
                className={`min-h-[44px] rounded-2xl text-xs border transition ${
                  soreness === value
                    ? `font-extrabold ${active}`
                    : "font-bold border-white/10 bg-white/[0.03] text-slate-400"
                }`}
              >
                {text}
              </button>
            ))}
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label htmlFor="f-calories" className={label}>
              کالری (اختیاری)
            </label>
            <input
              id="f-calories"
              type="number"
              step="10"
              min="0"
              max="10000"
              placeholder="2200"
              {...register("calories", { setValueAs: emptyToNull })}
              className={input}
            />
          </div>

          <div>
            <label htmlFor="f-protein" className={label}>
              پروتئین گرم (اختیاری)
            </label>
            <input
              id="f-protein"
              type="number"
              step="1"
              min="0"
              max="500"
              placeholder="160"
              {...register("protein", { setValueAs: emptyToNull })}
              className={input}
            />
          </div>
        </div>

        <div>
          <label htmlFor="f-notes" className={label}>
            یادداشت کوتاه
          </label>
          <textarea
            id="f-notes"
            rows={2}
            placeholder="مثلاً: تمرین سینه عالی بود، انرژی بالا..."
            {...register("notes")}
            className="neon-input w-full rounded-2xl px-3.5 py-2.5 resize-none"
          />
        </div>

        <button
          type="submit"
          disabled={addLog.isPending}
          className="w-full btn-neon min-h-[48px] rounded-2xl text-sm flex items-center justify-center gap-2 disabled:opacity-50"
        >
          <CheckCircle2 className="w-4 h-4" />
          {addLog.isPending ? "در حال ذخیره..." : "ذخیره در تاریخچه"}
        </button>
      </form>
    </div>
  );
}
