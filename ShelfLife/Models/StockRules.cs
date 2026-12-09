namespace ShelfLife.Models;

public enum StockLevel { SoldOut, Low, Available }

// Stock rule from the ShelfLife report, kept in one place:
//   0 copies = Sold Out, 1-3 copies = Low Stock, more than 3 = Available.
public static class StockRules
{
    public const int LowStockThreshold = 3;

    public static StockLevel GetLevel(int stockQuantity) =>
        stockQuantity <= 0 ? StockLevel.SoldOut :
        stockQuantity <= LowStockThreshold ? StockLevel.Low :
        StockLevel.Available;

    public static string Describe(int stockQuantity) => GetLevel(stockQuantity) switch
    {
        StockLevel.SoldOut => "Sold Out",
        StockLevel.Low => "Low Stock",
        _ => "Available"
    };
}
