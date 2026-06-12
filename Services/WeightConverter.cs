namespace UnitConversionApi.Services;

public class WeightConverter : IUnitConverter
{
    private readonly Dictionary<string, double> _units =
        new()
        {
            { "kilogram", 1 },
            { "gram", 0.001 },
            { "pound", 0.45359237 }
        };

    public bool CanConvert(string fromUnit, string toUnit)
    {
        return _units.ContainsKey(fromUnit.ToLower()) &&
               _units.ContainsKey(toUnit.ToLower());
    }

    public double Convert(double value, string fromUnit, string toUnit)
    {
        var kilograms = value * _units[fromUnit.ToLower()];
        return kilograms / _units[toUnit.ToLower()];
    }
}