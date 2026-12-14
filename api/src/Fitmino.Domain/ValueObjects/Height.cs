namespace Fitmino.Domain.ValueObjects;

public sealed class Height
{
    public decimal Centimeters { get; }

    private Height(decimal centimeters) => Centimeters = centimeters;

    public static Height FromCentimeters(decimal centimeters)
    {
        if (centimeters is < 50 or > 260)
            throw new ArgumentOutOfRangeException(
                nameof(centimeters),
                "Height must be between 50 and 260 cm."
            );
        return new Height(decimal.Round(centimeters, 1));
    }
}
