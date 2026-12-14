import { Zap } from "lucide-react";
import type { NavItemId } from "../lib/nav";
import { NAV_ITEMS } from "../lib/nav";
import { useLogout } from "../services/userService";
import { useNavigate } from "react-router-dom";

interface HeaderProps {
  view: NavItemId;
  onNavigate: (view: NavItemId) => void;
}

export default function Header({ view, onNavigate }: HeaderProps) {
  const logoutMutation = useLogout();
  const navigate = useNavigate();
  return (
    <header className="sticky top-0 z-40 bg-obsidian-950/80 backdrop-blur-2xl border-b border-white/[0.08]">
      <div className="max-w-7xl mx-auto px-3 sm:px-6 lg:px-8">
        <div className="h-14 sm:h-16 flex items-center justify-between gap-2">
          {/* Brand */}
          <div className="flex items-center gap-2.5 shrink-0">
            <div className="w-9 h-9 sm:w-10 sm:h-10 rounded-2xl bg-gradient-to-br from-emerald-400 via-cyan-400 to-violet-500 p-[1.5px] shadow-[0_0_20px_-4px_rgba(0,245,160,0.65)]">
              <div className="w-full h-full rounded-[14px] bg-obsidian-950 flex items-center justify-center">
                <Zap className="w-5 h-5 text-emerald-400" />
              </div>
            </div>
            <div className="leading-tight">
              <div className="flex items-center gap-1.5">
                <span className="text-base sm:text-lg font-black tracking-tight text-white">
                  فیت‌مینو
                </span>
                <span className="px-1.5 py-0.5 rounded-md text-[9px] font-extrabold bg-violet-500/20 text-violet-300 border border-violet-400/35">
                  AI
                </span>
              </div>
            </div>
          </div>

          {/* Desktop tabs */}
          <nav
            aria-label="ناوبری اصلی"
            className="hidden md:flex items-center p-1.5 rounded-2xl tab-shell gap-1"
          >
            {NAV_ITEMS.map(({ id, label, icon: Icon }) => (
              <button
                key={id}
                type="button"
                onClick={() => onNavigate(id)}
                className={`flex items-center gap-2 px-4 py-2 rounded-xl text-xs lg:text-sm font-bold transition ${
                  view === id
                    ? "top-tab-active"
                    : "text-slate-300 hover:text-white"
                }`}
              >
                <Icon className="w-4 h-4" />
                <span>{label}</span>
              </button>
            ))}
          </nav>

          {/* Quick actions */}
          <div className="flex items-center gap-1.5 sm:gap-2 shrink-0">
            <button
              type="button"
              onClick={() =>
                logoutMutation.mutate(undefined, {
                  onSettled: () => navigate("/login"),
                })
              }
              className="min-h-[38px] px-2.5 sm:px-3.5 rounded-xl bg-red-500/10 hover:bg-red-500/20 border border-red-400/30 text-red-300 text-xs font-bold flex items-center gap-1.5 transition tabular-nums"
            >
              <span className="sm:inline">خروج</span>
            </button>
          </div>
        </div>

        {/* Mobile tabs */}
        <div className="md:hidden pb-2.5 pt-0.5">
          <nav
            aria-label="تب‌های موبایل"
            className="grid grid-cols-4 gap-1 p-1 rounded-2xl tab-shell w-full"
          >
            {NAV_ITEMS.map(({ id, label, icon: Icon }) => (
              <button
                key={id}
                type="button"
                onClick={() => onNavigate(id)}
                className={`min-h-[46px] flex flex-col items-center justify-center gap-0.5 rounded-xl px-1 py-1.5 text-[11px] font-bold transition ${
                  view === id ? "top-tab-active" : "text-slate-400"
                }`}
              >
                <Icon className="w-4 h-4" />
                <span className="truncate max-w-full">{label}</span>
              </button>
            ))}
          </nav>
        </div>
      </div>
    </header>
  );
}
