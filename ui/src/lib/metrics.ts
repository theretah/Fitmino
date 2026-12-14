import type { LogDTO } from "../types/entities/LogDTO";
import type { DashboardSummaryDTO } from "../types/DashboardSummaryDTO";
import { fa } from "./utils";

/** Weight difference of a log versus the next (older) one, or null when ~unchanged / no older log. */
export function weightDiff(log: LogDTO, older?: LogDTO | null): number | null {
  if (!older) return null;
  const d = Number(log.weight) - Number(older.weight);
  return Math.abs(d) >= 0.05 ? d : null;
}

/** Persian summary sentence for the dashboard banner. The numbers come from the API. */
export function buildInsight(summary: DashboardSummaryDTO): string {
  const change =
    Math.abs(summary.totalChangeKg) < 0.1
      ? "وزن شما در دوره اخیر ثابت بوده است"
      : `وزن شما ${fa(Math.abs(summary.totalChangeKg).toFixed(1))} کیلوگرم ${
          summary.totalChangeKg < 0 ? "کاهش" : "افزایش"
        } داشته است`;

  const advice =
    summary.recoveryLevel === "High"
      ? "ریکاوری و انرژی شما عالی است؛ امروز زمان مناسبی برای تمرین پرفشار و رکوردشکنی است!"
      : summary.recoveryLevel === "Moderate"
      ? "ریکاوری شما متعادل است؛ یک تمرین استاندارد با کنترل شدت (RPE ۷ تا ۸) پیشنهاد می‌شود."
      : "خواب یا کوفتگی اخیر نشان می‌دهد بدن نیاز به ریکاوری فعال، کشش یا تمرین سبک‌تر دارد.";

  return `در ${fa(
    summary.logCount
  )} ثبت اخیر، ${change} و امتیاز ریکاوری شما ${fa(
    summary.recoveryScore
  )} از ۱۰۰ است. ${advice}`;
}
