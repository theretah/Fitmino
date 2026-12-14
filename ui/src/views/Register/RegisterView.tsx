import React, { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useRegister } from "../../services/userService";
import { getErrorMessage } from "../../lib/errors";
import { Zap } from "lucide-react";
import type { RegisterRequest } from "../../types/RegisterRequest";
import { useForm, type SubmitHandler } from "react-hook-form";

type RegisterFormValues = RegisterRequest & {
  confirmPassword: string;
};

const RegisterView = () => {
  useEffect(() => {
    document.title = "فیت‌مینو | ثبت نام";
  }, []);

  const registerMutation = useRegister();
  const navigate = useNavigate();

  const [showPassword, setShowPassword] = useState(false);

  const {
    register,
    handleSubmit,
    getValues,
    formState: { errors },
  } = useForm<RegisterFormValues>({
    defaultValues: {
      gender: "Male",
      weeklyDays: 3,
      trainingLevel: "Beginner",
      equipment: "BodyweightOnly",
    },
  });

  const submitFunction: SubmitHandler<RegisterFormValues> = (data) => {
    const { confirmPassword, ...request } = data;

    request.username = request.username.trim().toLowerCase();
    request.name = request.name.trim();

    registerMutation.mutate(request, {
      onSuccess: () => navigate("/login"),
    });
  };

  const inputClass =
    "w-full rounded-xl border border-slate-700 bg-slate-800/70 px-4 py-3 text-sm text-white outline-none transition placeholder:text-slate-500 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20";

  const labelClass = "mb-2 block text-sm font-medium text-slate-300";

  const errorClass = "mt-1 text-xs text-red-400";

  return (
    <main className="flex min-h-screen items-center justify-center bg-slate-950 px-4 py-12">
      <div className="w-full max-w-4xl">
        {/* Logo and heading */}
        <div className="mb-8 text-center">
          <div className="mx-auto mb-5 flex h-14 w-14 items-center justify-center">
            <div className="h-10 w-10 rounded-2xl bg-gradient-to-br from-emerald-400 via-cyan-400 to-violet-500 p-[1.5px] shadow-[0_0_20px_-4px_rgba(0,245,160,0.65)]">
              <div className="flex h-full w-full items-center justify-center rounded-[14px] bg-slate-950">
                <Zap className="h-5 w-5 text-emerald-400" />
              </div>
            </div>
          </div>

          <h1 className="text-3xl font-bold tracking-tight text-white">
            ساخت حساب فیت‌مینو
          </h1>

          <p className="mt-2 text-sm text-slate-400">
            اطلاعات خود را وارد کنید تا برنامه تمرینی مناسب شما را بسازیم.
          </p>
        </div>

        {/* Registration card */}
        <div className="rounded-2xl border border-slate-800 bg-slate-900 p-6 shadow-2xl sm:p-8">
          <form
            className="flex flex-col gap-7"
            onSubmit={handleSubmit(submitFunction)}
          >
            {/* ================= PERSONAL INFORMATION ================= */}
            <section className="space-y-5">
              <div>
                <h2 className="text-base font-semibold text-white">
                  اطلاعات شخصی
                </h2>
                <p className="mt-1 text-sm text-slate-400">
                  اطلاعات اولیه خود را وارد کنید.
                </p>
              </div>

              <div className="grid grid-cols-1 gap-5 sm:grid-cols-2">
                {/* Username */}
                <div>
                  <label htmlFor="username" className={labelClass}>
                    نام کاربری
                  </label>

                  <input
                    {...register("username", {
                      required: "نام کاربری خود را وارد کنید",
                      setValueAs: (value: string) => value.trim().toLowerCase(),
                      pattern: {
                        value: /^[a-z0-9]{3,32}$/,
                        message:
                          "۳ تا ۳۲ حرف؛ فقط حروف انگلیسی و عدد (بدون فاصله و نقطه)",
                      },
                    })}
                    dir="ltr"
                    id="username"
                    type="text"
                    autoComplete="username"
                    placeholder="arash"
                    className={inputClass}
                  />

                  {errors.username && (
                    <p className={errorClass}>{errors.username.message}</p>
                  )}
                </div>

                {/* Name */}
                <div>
                  <label htmlFor="Name" className={labelClass}>
                    نام نمایشی
                  </label>

                  <input
                    {...register("name", {
                      required: "نام نمایشی خود را وارد کنید",
                      minLength: {
                        value: 2,
                        message: "نام باید شامل حداقل 2 حرف باشد",
                      },
                      setValueAs: (value: string) => value.trim(),
                    })}
                    dir="ltr"
                    id="Name"
                    type="text"
                    autoComplete="Name"
                    placeholder="آرش"
                    className={inputClass}
                  />

                  {errors.name && (
                    <p className={errorClass}>{errors.name.message}</p>
                  )}
                </div>
              </div>

              <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
                {/* Gender */}
                <div>
                  <label htmlFor="gender" className={labelClass}>
                    جنسیت
                  </label>

                  <select
                    {...register("gender")}
                    id="gender"
                    className={inputClass}
                  >
                    <option value="Male">مرد</option>
                    <option value="Female">زن</option>
                  </select>
                </div>

                {/* Age */}
                <div>
                  <label htmlFor="age" className={labelClass}>
                    سن
                  </label>

                  <input
                    {...register("age", {
                      required: "سن خود را وارد کنید",
                      valueAsNumber: true,
                      min: {
                        value: 13,
                        message: "حداقل سن 13 سال است",
                      },
                      max: {
                        value: 100,
                        message: "حداکثر سن 100 سال است",
                      },
                    })}
                    dir="ltr"
                    id="age"
                    type="number"
                    placeholder="24"
                    className={inputClass}
                  />

                  {errors.age && (
                    <p className={errorClass}>{errors.age.message}</p>
                  )}
                </div>

                {/* Height */}
                <div>
                  <label htmlFor="height" className={labelClass}>
                    قد (cm)
                  </label>

                  <input
                    {...register("height", {
                      required: "قد خود را به سانتی متر وارد کنید",
                      valueAsNumber: true,
                      min: {
                        value: 50,
                        message: "حداقل قد 50 سانتی متر است",
                      },
                      max: {
                        value: 260,
                        message: "حداکثر قد 260 سانتی متر است",
                      },
                    })}
                    dir="ltr"
                    id="height"
                    type="number"
                    placeholder="180"
                    className={inputClass}
                  />

                  {errors.height && (
                    <p className={errorClass}>{errors.height.message}</p>
                  )}
                </div>

                {/* Weight */}
                <div>
                  <label htmlFor="weight" className={labelClass}>
                    وزن (kg)
                  </label>

                  <input
                    {...register("weight", {
                      required: "وزن خود را به کیلوگرم وارد کنید",
                      valueAsNumber: true,
                      min: {
                        value: 30,
                        message: "حداقل وزن 30 کیلوگرم است",
                      },
                      max: {
                        value: 500,
                        message: "حداکثر وزن 500 کیلوگرم است",
                      },
                    })}
                    dir="ltr"
                    id="weight"
                    type="number"
                    placeholder="80"
                    className={inputClass}
                  />

                  {errors.weight && (
                    <p className={errorClass}>{errors.weight.message}</p>
                  )}
                </div>
              </div>
            </section>

            <div className="border-t border-slate-800" />

            {/* ================= SPORTS INFORMATION ================= */}
            <section className="space-y-5">
              <div>
                <h2 className="text-base font-semibold text-white">
                  اطلاعات ورزشی
                </h2>
                <p className="mt-1 text-sm text-slate-400">
                  وضعیت تمرینی و امکانات ورزشی خود را مشخص کنید.
                </p>
              </div>

              <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
                {/* Target Weight */}
                <div>
                  <label htmlFor="targetWeight" className={labelClass}>
                    وزن هدف (kg)
                  </label>

                  <input
                    {...register("targetWeight", {
                      required: "وزن هدف خود را به کیلوگرم وارد کنید",
                      valueAsNumber: true,
                      min: {
                        value: 30,
                        message: "حداقل وزن 30 کیلوگرم است",
                      },
                      max: {
                        value: 500,
                        message: "حداکثر وزن 500 کیلوگرم است",
                      },
                    })}
                    dir="ltr"
                    id="targetWeight"
                    type="number"
                    placeholder="75"
                    className={inputClass}
                  />

                  {errors.targetWeight && (
                    <p className={errorClass}>{errors.targetWeight.message}</p>
                  )}
                </div>

                {/* Weekly Days */}
                <div>
                  <label htmlFor="weeklyDays" className={labelClass}>
                    چند روز در هفته
                  </label>

                  <select
                    {...register("weeklyDays", {
                      valueAsNumber: true,
                    })}
                    id="weeklyDays"
                    className={inputClass}
                  >
                    {[1, 2, 3, 4, 5, 6, 7].map((day) => (
                      <option key={day} value={day}>
                        {day} روز
                      </option>
                    ))}
                  </select>
                </div>

                {/* Training Level */}
                <div>
                  <label htmlFor="trainingLevel" className={labelClass}>
                    سطح تمرینات
                  </label>

                  <select
                    {...register("trainingLevel")}
                    id="trainingLevel"
                    className={inputClass}
                  >
                    <option value="Beginner">مبتدی</option>
                    <option value="Intermediate">متوسط</option>
                    <option value="Advanced">پیشرفته</option>
                  </select>
                </div>

                {/* Equipment */}
                <div>
                  <label htmlFor="equipment" className={labelClass}>
                    وسایل ورزشی
                  </label>

                  <select
                    {...register("equipment")}
                    id="equipment"
                    className={inputClass}
                  >
                    <option value="BodyweightOnly">فقط وزن بدن</option>
                    <option value="FullGym">باشگاه کامل</option>
                    <option value="HomeDumbbells">دمبل در منزل</option>
                  </select>
                </div>
              </div>
            </section>

            <div className="border-t border-slate-800" />

            {/* ================= ACCOUNT INFORMATION ================= */}
            <section className="space-y-5">
              <div>
                <h2 className="text-base font-semibold text-white">
                  اطلاعات حساب کاربری
                </h2>
                <p className="mt-1 text-sm text-slate-400">
                  برای حساب خود یک گذرواژه انتخاب کنید.
                </p>
              </div>

              <div className="grid grid-cols-1 gap-5 sm:grid-cols-2">
                {/* Password */}
                <div>
                  <label htmlFor="password" className={labelClass}>
                    گذرواژه
                  </label>

                  <input
                    {...register("password", {
                      required: "پسورد خود را وارد کنید",
                      minLength: {
                        value: 8,
                        message: "پسورد باید شامل حداقل 8 حرف باشد",
                      },
                    })}
                    dir="ltr"
                    id="password"
                    type={showPassword ? "text" : "password"}
                    autoComplete="new-password"
                    placeholder="حداقل 8 حرف"
                    className={inputClass}
                  />

                  {errors.password && (
                    <p className={errorClass}>{errors.password.message}</p>
                  )}
                </div>

                {/* Confirm Password */}
                <div>
                  <div className="mb-2 flex items-center justify-between">
                    <label
                      htmlFor="confirmPassword"
                      className="text-sm font-medium text-slate-300"
                    >
                      تکرار گذرواژه
                    </label>

                    <span
                      onClick={() => setShowPassword((prev) => !prev)}
                      className="text-xs font-medium text-indigo-400 transition hover:text-indigo-300"
                      style={{ cursor: "pointer" }}
                    >
                      {showPassword ? "پنهان کردن" : "نمایان کردن"}
                    </span>
                  </div>

                  <input
                    {...register("confirmPassword", {
                      required: "پسورد خود را تکرار کنید",
                      validate: (value) =>
                        value === getValues().password ||
                        "پسورد ها همخوانی ندارند",
                    })}
                    dir="ltr"
                    id="confirmPassword"
                    type={showPassword ? "text" : "password"}
                    autoComplete="new-password"
                    placeholder="تکرار گذرواژه"
                    className={inputClass}
                  />

                  {errors.confirmPassword && (
                    <p className={errorClass}>
                      {errors.confirmPassword.message}
                    </p>
                  )}
                </div>
              </div>
            </section>

            {/* ================= SERVER ERROR ================= */}
            {registerMutation.isError && (
              <div
                role="alert"
                className="rounded-xl border border-red-500/20 bg-red-500/10 px-4 py-3 text-sm text-red-400"
              >
                {getErrorMessage(registerMutation.error)}
              </div>
            )}

            {/* ================= SUBMIT ================= */}
            <button
              type="submit"
              disabled={registerMutation.isPending}
              className="flex w-full items-center justify-center gap-2 rounded-xl bg-indigo-600 px-4 py-3 text-sm font-semibold text-white transition hover:bg-indigo-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {registerMutation.isPending ? (
                <>
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white/30 border-t-white" />
                  در حال ساخت حساب...
                </>
              ) : (
                "ساخت حساب کاربری"
              )}
            </button>
          </form>

          {/* Login link */}
          <div className="my-6 flex items-center gap-4">
            <div className="h-px flex-1 bg-slate-800" />
          </div>

          <p className="text-center text-sm text-slate-400">
            حساب کاربری دارید؟{" "}
            <Link
              to="/login"
              className="font-semibold text-indigo-400 transition hover:text-indigo-300"
            >
              ورود به حساب
            </Link>
          </p>
        </div>

        {/* Footer */}
        <p
          dir="rtl"
          className="mt-8 text-center text-xs leading-6 text-slate-600"
        >
          با ایجاد حساب کاربری، شما با شرایط خدمات و سیاست حفظ حریم خصوصی ما
          موافقت می‌کنید.
        </p>
      </div>
    </main>
  );
};

export default RegisterView;
