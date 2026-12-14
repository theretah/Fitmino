import React, { useEffect, useState } from "react";
import { useGetUser, useLogin } from "../../services/userService";
import { Navigate, useNavigate } from "react-router-dom";
import { getErrorMessage } from "../../lib/errors";
import { Zap } from "lucide-react";

const LoginView = () => {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);

  useEffect(() => {
    document.title = "فیت‌مینو | ورود به حساب";
  }, []);

  const login = useLogin();

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!username.trim() || !password) return;
    login.mutate({ username, password }, { onSuccess: () => navigate("/") });
  };

  const handleRegsiterClick = () => {
    navigate("/register");
  };

  const navigate = useNavigate();

  const { data: user } = useGetUser();
  if (user) return <Navigate to="/" replace />;

  return (
    <main className="min-h-screen bg-slate-950 flex items-center justify-center px-4 py-12">
      <div className="w-full max-w-md">
        {/* Logo */}
        <div className="mb-8 text-center">
          <div className="mx-auto mb-5 flex h-14 w-14 items-center justify-center rounded-2xl">
            <div className="w-9 h-9 sm:w-10 sm:h-10 rounded-2xl bg-gradient-to-br from-emerald-400 via-cyan-400 to-violet-500 p-[1.5px] shadow-[0_0_20px_-4px_rgba(0,245,160,0.65)]">
              <div className="w-full h-full rounded-[14px] bg-obsidian-950 flex items-center justify-center">
                <Zap className="w-5 h-5 text-emerald-400" />
              </div>
            </div>
          </div>

          <h1 className="text-3xl font-bold tracking-tight text-white">
            به فیت‌مینو خوش برگشتید!
          </h1>

          <p className="mt-2 text-sm text-slate-400">
            برای ادامه وارد حساب کاربری خود شوید.
          </p>
        </div>

        {/* Card */}
        <div className="rounded-2xl border border-slate-800 bg-slate-900 p-8 shadow-2xl">
          <form onSubmit={handleSubmit} className="space-y-5">
            {/* Username */}
            <div>
              <label
                htmlFor="username"
                className="mb-2 block text-sm font-medium text-slate-300"
              >
                نام کاربری
              </label>

              <input
                dir="ltr"
                id="username"
                type="text"
                autoComplete="username"
                required
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                placeholder="arash"
                className="w-full rounded-xl border border-slate-700 bg-slate-800/70 px-4 py-3 text-sm text-white outline-none transition placeholder:text-slate-500 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20"
              />
            </div>

            {/* Password */}
            <div>
              <div className="mb-2 flex items-center justify-between">
                <label
                  htmlFor="password"
                  className="text-sm font-medium text-slate-300"
                >
                  گذرواژه
                </label>

              </div>

              <div className="relative">
                <input
                  dir="ltr"
                  id="password"
                  type={showPassword ? "text" : "password"}
                  autoComplete="current-password"
                  required
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder="Enter your password"
                  className="w-full rounded-xl border border-slate-700 bg-slate-800/70 px-4 py-3 pr-16 text-sm text-white outline-none transition placeholder:text-slate-500 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20"
                />

                <button
                  type="button"
                  onClick={() => setShowPassword(!showPassword)}
                  className="absolute right-4 top-1/2 -translate-y-1/2 text-xs font-medium text-slate-400 hover:text-white"
                >
                  {showPassword ? "Hide" : "Show"}
                </button>
              </div>
            </div>

            {/* Error */}
            {login.isError && (
              <div
                role="alert"
                className="rounded-xl border border-red-500/20 bg-red-500/10 px-4 py-3 text-sm text-red-400"
              >
                {getErrorMessage(login.error)}
              </div>
            )}

            {/* Submit */}
            <button
              type="submit"
              disabled={login.isPending}
              className="flex w-full items-center justify-center gap-2 rounded-xl bg-indigo-600 px-4 py-3 text-sm font-semibold text-white transition hover:bg-indigo-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {login.isPending ? (
                <>
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white/30 border-t-white" />
                  Signing in...
                </>
              ) : (
                "ورود"
              )}
            </button>
          </form>

          <div className="my-6 flex items-center gap-4">
            <div className="h-px flex-1 bg-slate-800" />
          </div>

          <p className="text-center text-sm text-slate-400">
            حساب کاربری ندارید؟{" "}
            <button
              onClick={() => handleRegsiterClick()}
              className="font-semibold text-indigo-400 hover:text-indigo-300"
            >
              ساخت حساب کاربری
            </button>
          </p>
        </div>
      </div>
    </main>
  );
};

export default LoginView;
