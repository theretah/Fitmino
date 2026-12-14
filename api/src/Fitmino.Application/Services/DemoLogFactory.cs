using Fitmino.Domain.Entities;
using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Application.Services;

public static class DemoLogFactory
{
    private const SorenessLevel L = SorenessLevel.Low,
        M = SorenessLevel.Medium,
        H = SorenessLevel.High;

    private static readonly (
        int Off,
        decimal W,
        decimal Bf,
        decimal Sl,
        int En,
        SorenessLevel Sr,
        int Cal,
        int Pro,
        string Note
    )[] Rows =
    {
        (13, 87.4m, 20.8m, 6.5m, 6, M, 2520, 145, "شروع دوره جدید و تمرین فول‌بادی"),
        (12, 87.1m, 20.6m, 7.5m, 7, L, 2340, 158, "تمرین پوش (سینه و سرشانه) با ریتم کنترل‌شده"),
        (11, 86.9m, 20.5m, 8.0m, 8, M, 2290, 162, "تمرین پول و زیربغل، کیفیت خواب عالی"),
        (10, 87.0m, 20.5m, 6.0m, 5, H, 2410, 142, "کم‌خوابی و کوفتگی بالا — فقط پیاده‌روی سبک"),
        (9, 86.5m, 20.3m, 7.5m, 8, L, 2260, 165, "روز پا سنگین (اسکوات و ددلیفت رومانیایی)"),
        (8, 86.3m, 20.1m, 7.0m, 7, H, 2270, 160, "کوفتگی چهارسر، کشش و ریکاوری فعال"),
        (
            7,
            86.0m,
            19.9m,
            8.5m,
            9,
            L,
            2210,
            170,
            "رکورد جدید پرس بالاسینه دمبل با انرژی فوق‌العاده"
        ),
        (6, 85.8m, 19.8m, 7.5m, 8, M, 2230, 164, "پشت و جلوبازو + ۱۵ دقیقه هوازی"),
        (5, 85.9m, 19.8m, 6.5m, 6, M, 2380, 152, "روز پرمشغله، تمرین شکم و کاردیو کوتاه"),
        (4, 85.5m, 19.6m, 8.0m, 8, L, 2220, 168, "سرشانه و بازو با پمپ عالی"),
        (3, 85.2m, 19.4m, 7.5m, 8, M, 2190, 172, "تمرین پا و همسترینگ + تغذیه منظم"),
        (2, 85.0m, 19.3m, 7.0m, 7, H, 2250, 162, "کمی خستگی پاها، ۴۰ دقیقه پیاده‌روی تند"),
        (1, 84.8m, 19.1m, 8.0m, 9, L, 2200, 170, "تمرین پوش پرشدت و ریکاوری عالی"),
        (0, 84.5m, 18.9m, 7.5m, 8, L, 2180, 170, "حس سبکی و آمادگی کامل برای ادامه روند"),
    };

    public static List<DailyLog> Build(Guid userId, DateOnly today, ISet<DateOnly> existingDates)
    {
        var result = new List<DailyLog>();
        foreach (var r in Rows)
        {
            var date = today.AddDays(-r.Off);
            if (existingDates.Contains(date))
                continue;
            result.Add(
                new DailyLog
                {
                    UserId = userId,
                    Date = date,
                    CreatedAtUtc = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                    Weight = Weight.FromKilograms(r.W),
                    BodyFat = r.Bf,
                    SleepHours = r.Sl,
                    Energy = r.En,
                    Soreness = r.Sr,
                    Calories = r.Cal,
                    ProteinGrams = r.Pro,
                    Notes = r.Note,
                }
            );
        }
        return result;
    }
}
