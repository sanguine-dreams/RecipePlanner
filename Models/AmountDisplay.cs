namespace RecipePlanner.Models;

public static class AmountDisplay
{
    // 1250 Grams → "1.25 kg", 500 Milliliters → "500 ml", 3 Singles → "3"
    public static string Show(decimal amount, Unit unit) =>
        unit switch
        {
            Unit.Grams when amount >= 1000 => $"{amount / 1000:0.##} kg",
            Unit.Grams => $"{amount:0.##} g",
            Unit.Milliliters when amount >= 1000 => $"{amount / 1000:0.##} L",
            Unit.Milliliters => $"{amount:0.##} ml",
            _ => $"{amount:0.##}",
        };
}
