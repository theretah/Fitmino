import { useEffect, useState } from "react";
import { Navigate } from "react-router-dom";
import Header from "../components/Header";
import { useGetUser } from "../services/userService";
import DashboardView from "./Dashboard/DashboardView";
import LogsView from "./Logs/LogsView";
import ProfileView from "./Profile/ProfileView";
import CoachView from "./Coach/CoachView";
import type { NavItemId } from "../lib/nav";

const MainView = () => {
  useEffect(() => {
    document.title = "فیت‌مینو | داشبورد هوشمند سلامتی و مربی هوش مصنوعی";
  }, []);

  const [view, setView] = useState<NavItemId>("dashboard");

  useEffect(() => {
    window.scrollTo({ top: 0, behavior: "smooth" });
  }, [view]);

  const { data: user, isLoading, isError } = useGetUser();

  if (isLoading) {
    return (
      <div className="min-h-screen grid place-items-center bg-obsidian-950 text-slate-300">
        در حال دریافت اطلاعات...
      </div>
    );
  }
  if (isError) {
    return (
      <div className="min-h-screen grid place-items-center bg-obsidian-950 p-6 text-center">
        <p className="text-white font-bold">ارتباط با سرور برقرار نشد</p>
      </div>
    );
  }
  if (!user) return <Navigate to="/login" replace />;

  return (
    <>
      <div className="ambient-mesh" />
      <div className="ambient-grid" />
      <Header view={view} onNavigate={setView} />
      <main className="relative z-10 max-w-7xl mx-auto px-3 sm:px-6 lg:px-8 py-4 sm:py-7 pb-12">
        {view === "dashboard" && (
          <DashboardView
            user={user}
            onNavigate={setView}
            onOpenCoach={() => setView("coach")}
          />
        )}
        {view === "logs" && <LogsView />}
        {view === "coach" && <CoachView user={user} />}
        {view === "profile" && <ProfileView user={user} />}
      </main>
    </>
  );
};

export default MainView;
