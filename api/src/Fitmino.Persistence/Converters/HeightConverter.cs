using Fitmino.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Fitmino.Persistence.Converters;

public sealed class HeightConverter()
    : ValueConverter<Height, decimal>(h => h.Centimeters, v => Height.FromCentimeters(v));
