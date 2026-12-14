import { useEffect } from "react";
import { Save } from "lucide-react";
import { useForm } from "react-hook-form";
import { useUI } from "../../components/UIProvider";
import { getErrorMessage } from "../../lib/errors";
import { fa } from "../../lib/utils";
import {
  useProfileCalculations,
  useUpdateProfile,
} from "../../services/profileService";
import type { User } from "../../types/entities/User";

interface ProfileViewProps {
  user: User;
}

type ProfileFormValues = Pick<
  User,
  | "name"
  | "age"
  | "gender"
  | "height"
  | "targetWeight"
  | "level"
  | "equipment"
  | "weeklyDays"
>;

const toFormValues = (user: User): ProfileFormValues => ({
  name: user.name,
  age: user.age,
  gender: user.gender,
  height: user.height,
  targetWeight: user.targetWeight,
  level: user.level,
  equipment: user.equipment,
  weeklyDays: user.weeklyDays,
});

export default function ProfileView({ user }: ProfileViewProps) {
  const { showToast } = useUI();
  const updateProfile = useUpdateProfile();
  const { data: calc } = useProfileCalculations();

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isDirty },
  } = useForm<ProfileFormValues>({ defaultValues: toFormValues(user) });

  useEffect(() => {
    reset(toFormValues(user));
  }, [user, reset]);

  const saving = updateProfile.isPending;

  const submit = async (data: ProfileFormValues) => {
    try {
      await updateProfile.mutateAsync({
        ...data,
        name: data.name.trim(),
        weight: user.weight,
      });
      showToast("پروفایل و اهداف شما ذخیره شد!", "success");
    } catch (error) {
      showToast(getErrorMessage(error), "error");
    }
  };

  const label = "block text-xs font-semibold text-slate-300 mb-1.5";

  const input = "neon-input w-full rounded-2xl px-3.5 py-2.5 tabular-nums";

  return (
    <section className="space-y-5 view-enter">
      <div>
        <h2 className="text-xl sm:text-2xl font-black text-white">
          پروفایل ورزشی و اهداف
        </h2>
        <p className="text-xs sm:text-sm text-slate-400 mt-0.5">
          تمامی محاسبات متابولیسم، BMI و الگوریتم مربی هوشمند بر پایه این
          اطلاعات است.
        </p>
      </div>

      {/* Calculations */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 sm:gap-4">
        <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-emerald-400/25">
          <span className="text-xs text-slate-400 block mb-1">
            محدوده وزن ایده‌آل (BMI نرمال)
          </span>
          <span className="text-xl sm:text-2xl font-black text-emerald-300 tabular-nums">
            {calc
              ? `${fa(calc.healthyMinWeight)} تا ${fa(
                  calc.healthyMaxWeight
                )} کیلو`
              : "—"}
          </span>
        </div>

        <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-cyan-400/25">
          <span className="text-xs text-slate-400 block mb-1">
            تخمین BMR / کالری نگهداری (TDEE)
          </span>
          <span className="text-xl sm:text-2xl font-black text-cyan-300 tabular-nums">
            {calc
              ? `${fa(calc.restingCalories)} / ${fa(
                  calc.maintenanceCalories
                )} کالری`
              : "—"}
          </span>
        </div>

        <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-5 border border-violet-400/25">
          <span className="text-xs text-slate-400 block mb-1">
            پروتئین روزانه پیشنهادی
          </span>
          <span className="text-xl sm:text-2xl font-black text-violet-300 tabular-nums">
            {calc
              ? `${fa(calc.proteinLowGrams)} تا ${fa(
                  calc.proteinHighGrams
                )} گرم`
              : "—"}
          </span>
        </div>
      </div>

      {/* Profile Form */}
      <div className="glass-card rounded-2xl sm:rounded-3xl p-4 sm:p-6">
        <form onSubmit={handleSubmit(submit)} className="space-y-4">
          {/* Personal Information */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3.5">
            <div>
              <label htmlFor="name" className={label}>
                نام
              </label>
              <input
                id="name"
                type="text"
                {...register("name", {
                  required: "نام الزامی است",
                  setValueAs: (value: string) => value.trim(),
                })}
                className={input}
              />
              {errors.name && (
                <p className="text-xs text-red-400 mt-1">
                  {errors.name.message}
                </p>
              )}
            </div>

            <div>
              <label htmlFor="age" className={label}>
                سن (سال)
              </label>
              <input
                id="age"
                type="number"
                min={13}
                max={100}
                {...register("age", {
                  required: "سن الزامی است",
                  valueAsNumber: true,
                  min: { value: 13, message: "حداقل سن ۱۳ است" },
                  max: { value: 100, message: "حداکثر سن ۱۰۰ است" },
                })}
                className={input}
              />
              {errors.age && (
                <p className="text-xs text-red-400 mt-1">
                  {errors.age.message}
                </p>
              )}
            </div>

            <div>
              <label htmlFor="gender" className={label}>
                جنسیت
              </label>
              <select
                id="gender"
                {...register("gender", {
                  required: "جنسیت را انتخاب کنید",
                })}
                className={input}
              >
                <option value="">انتخاب کنید</option>
                <option value="Male">مرد</option>
                <option value="Female">زن</option>
              </select>
              {errors.gender && (
                <p className="text-xs text-red-400 mt-1">
                  {errors.gender.message}
                </p>
              )}
            </div>

            <div>
              <label htmlFor="height" className={label}>
                قد (سانتی‌متر)
              </label>
              <input
                id="height"
                type="number"
                min={50}
                max={260}
                {...register("height", {
                  required: "قد الزامی است",
                  valueAsNumber: true,
                  min: { value: 50, message: "حداقل قد ۵۰ است" },
                  max: { value: 260, message: "حداکثر قد ۲۶۰ است" },
                })}
                className={input}
              />
              {errors.height && (
                <p className="text-xs text-red-400 mt-1">
                  {errors.height.message}
                </p>
              )}
            </div>
          </div>

          {/* Sports Information */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3.5">
            <div>
              <label htmlFor="targetWeight" className={label}>
                وزن هدف (کیلوگرم)
              </label>
              <input
                id="targetWeight"
                type="number"
                step="0.1"
                min={1}
                max={500}
                {...register("targetWeight", {
                  required: "وزن هدف الزامی است",
                  valueAsNumber: true,
                  min: { value: 1, message: "حداقل وزن ۱ است" },
                  max: { value: 500, message: "حداکثر وزن ۵۰۰ است" },
                })}
                className={input}
              />
              {errors.targetWeight && (
                <p className="text-xs text-red-400 mt-1">
                  {errors.targetWeight.message}
                </p>
              )}
            </div>

            <div>
              <label htmlFor="level" className={label}>
                سطح آمادگی
              </label>
              <select
                id="level"
                {...register("level", { required: true })}
                className={input}
              >
                <option value={"Beginner"}>مبتدی</option>
                <option value={"Intermediate"}>متوسط</option>
                <option value={"Advanced"}>حرفه‌ای</option>
              </select>
            </div>

            <div>
              <label htmlFor="equipment" className={label}>
                تجهیزات در دسترس
              </label>
              <select
                id="equipment"
                {...register("equipment", { required: true })}
                className={input}
              >
                <option value={"FullGym"}>باشگاه کامل</option>
                <option value={"HomeDumbbells"}>دمبل در خانه</option>
                <option value={"BodyweightOnly"}>وزن بدن</option>
              </select>
            </div>

            <div>
              <label htmlFor="weeklyDays" className={label}>
                روزهای تمرین در هفته
              </label>
              <select
                id="weeklyDays"
                {...register("weeklyDays", {
                  required: true,
                  valueAsNumber: true,
                })}
                className={input}
              >
                {[1, 2, 3, 4, 5, 6, 7].map((d) => (
                  <option key={d} value={d}>
                    {fa(d)} روز در هفته
                  </option>
                ))}
              </select>
            </div>
          </div>

          {/* Actions */}
          <div className="pt-2 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <span className="text-[11px] text-slate-500">
              نام کاربری:{" "}
              <code className="text-slate-300 font-mono" dir="ltr">
                {user.username}
              </code>
            </span>

            <button
              type="submit"
              disabled={saving || !isDirty}
              className="btn-neon min-h-[46px] px-7 rounded-2xl text-sm flex items-center justify-center gap-2 disabled:opacity-50"
            >
              <Save className="w-4 h-4" />
              {saving ? "در حال ذخیره..." : "ذخیره پروفایل و اهداف"}
            </button>
          </div>
        </form>
      </div>
    </section>
  );
}
