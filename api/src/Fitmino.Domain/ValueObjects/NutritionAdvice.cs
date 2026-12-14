namespace Fitmino.Domain.ValueObjects;

public sealed class NutritionAdvice
{
    public string Calories { get; set; } = string.Empty;
    public string Protein { get; set; } = string.Empty;
    public string Recovery { get; set; } = string.Empty;
    public string Advice { get; set; } = string.Empty;

    public NutritionAdvice() { }

    public NutritionAdvice(string calories, string protein, string recovery, string advice)
    {
        Calories = calories;
        Protein = protein;
        Recovery = recovery;
        Advice = advice;
    }
}
