using Fitmino.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Fitmino.Persistence.Converters;

public sealed class WeightConverter()
    : ValueConverter<Weight, decimal>(w => w.Kilograms, v => Weight.FromKilograms(v));
