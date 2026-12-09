using System.Globalization;

namespace ShelfLife.Models;

// One place to format prices, so every page shows money the same way: S$12.90
public static class Money
{
    public static string Format(decimal amount) =>
        "S$" + amount.ToString("0.00", CultureInfo.InvariantCulture);
}
