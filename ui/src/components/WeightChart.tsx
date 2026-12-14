import { useEffect, useMemo, useRef } from "react";
import { Chart, registerables } from "chart.js";
import { LineChart } from "lucide-react";
import { fa, shortChartDate } from "../lib/utils";
import type { LogDTO } from "../types/entities/LogDTO";

Chart.register(...registerables);

const TICK_FONT = { family: "Vazirmatn", size: 10 };

interface WeightChartProps {
  /** Logs are newest-first. */
  logs: LogDTO[];
  range: "7" | "14" | "30" | "all";
  metric: "energy" | "bodyFat";
}

/** Displays weight alongside energy or body-fat history. */
export default function WeightChart({ logs, range, metric }: WeightChartProps) {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);

  const list = useMemo(() => {
    const asc = [...logs].reverse();
    return range === "all" ? asc : asc.slice(-Number(range));
  }, [logs, range]);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas || !list.length) return undefined;

    const ctx = canvas.getContext("2d");
    if (!ctx) return undefined;
    const isEnergy = metric === "energy";

    const g1 = ctx.createLinearGradient(0, 0, 0, 290);
    g1.addColorStop(0, "rgba(0, 245, 160, 0.34)");
    g1.addColorStop(1, "rgba(0, 245, 160, 0)");
    const g2 = ctx.createLinearGradient(0, 0, 0, 290);
    g2.addColorStop(0, "rgba(6, 182, 212, 0.22)");
    g2.addColorStop(1, "rgba(6, 182, 212, 0)");

    const chart = new Chart(ctx, {
      type: "line",
      data: {
        labels: list.map((i) => shortChartDate(i.date)),
        datasets: [
          {
            label: "وزن (کیلو)",
            data: list.map((i) => Number(i.weight)),
            yAxisID: "yW",
            borderColor: "#00F5A0",
            backgroundColor: g1,
            borderWidth: 2.8,
            fill: true,
            tension: 0.4,
            pointBackgroundColor: "#050811",
            pointBorderColor: "#00F5A0",
            pointBorderWidth: 2.2,
            pointRadius: 3.5,
            pointHoverRadius: 6,
          },
          {
            label: isEnergy ? "انرژی (۱-۱۰)" : "درصد چربی (٪)",
            data: list.map((i) =>
              isEnergy
                ? Number(i.energy || 0)
                : i.bodyFat
                ? Number(i.bodyFat)
                : null
            ),
            yAxisID: "yS",
            borderColor: "#06B6D4",
            backgroundColor: g2,
            borderWidth: 2,
            borderDash: [5, 4],
            fill: true,
            tension: 0.4,
            spanGaps: true,
            pointRadius: 3,
            pointBackgroundColor: "#050811",
            pointBorderColor: "#06B6D4",
          },
        ],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        interaction: { mode: "index", intersect: false },
        plugins: {
          legend: {
            position: "top",
            align: "end",
            rtl: true,
            labels: {
              color: "#CBD5E1",
              usePointStyle: true,
              boxWidth: 8,
              font: { family: "Vazirmatn", size: 11, weight: 600 },
            },
          },
          tooltip: {
            rtl: true,
            backgroundColor: "rgba(10, 15, 30, 0.96)",
            borderColor: "rgba(0, 245, 160, 0.35)",
            borderWidth: 1,
            cornerRadius: 12,
            padding: 10,
            titleFont: { family: "Vazirmatn", size: 12, weight: 700 },
            bodyFont: { family: "Vazirmatn", size: 11 },
            callbacks: {
              label: (c) =>
                ` ${c.dataset.label}: ${
                  c.parsed.y !== null ? fa(c.parsed.y) : "ثبت‌نشده"
                }`,
            },
          },
        },
        scales: {
          x: {
            grid: { color: "rgba(255,255,255,0.04)" },
            ticks: { color: "#94A3B8", font: TICK_FONT, maxRotation: 0 },
          },
          yW: {
            position: "right",
            grid: { color: "rgba(255,255,255,0.05)" },
            ticks: {
              color: "#00F5A0",
              font: TICK_FONT,
              callback: (v) => fa(v),
            },
          },
          yS: {
            position: "left",
            min: isEnergy ? 0 : undefined,
            max: isEnergy ? 10 : undefined,
            grid: { drawOnChartArea: false },
            ticks: {
              color: "#06B6D4",
              font: TICK_FONT,
              callback: (v) => fa(v),
            },
          },
        },
      },
    });

    return () => chart.destroy();
  }, [list, metric]);

  return (
    <div className="relative w-full h-[240px] sm:h-[310px]">
      <canvas ref={canvasRef} />
      {!list.length && (
        <div className="absolute inset-0 rounded-2xl border border-dashed border-white/10 bg-obsidian-950/60 flex flex-col items-center justify-center text-center p-4">
          <LineChart className="w-8 h-8 text-slate-500 mb-2" />
          <p className="text-xs sm:text-sm font-bold text-slate-300">
            هنوز نقطه‌ای برای نمایش نمودار ثبت نشده
          </p>
          <p className="text-[11px] text-slate-500 mt-1">
            وضعیت امروز را ثبت کنید یا داده نمونه را بارگذاری کنید
          </p>
        </div>
      )}
    </div>
  );
}
