namespace Fitmino.Domain.ValueObjects;

public sealed class Weight
{
    public decimal Kilograms { get; }

    private Weight(decimal kilograms) => Kilograms = kilograms;

    public static Weight FromKilograms(decimal kilograms)
    {
        if (kilograms is <= 0 or > 500)
            throw new ArgumentOutOfRangeException(
                nameof(kilograms),
                "Weight must be between 0 and 500 kg."
            );
        return new Weight(decimal.Round(kilograms, 2));
    }
}
