namespace ShelfLife.Models;

// The four copy conditions from the ShelfLife report.
// Stored in SQL Server as a tinyint (1-4) because the enum is based on byte.
public enum BookCondition : byte
{
    New = 1,
    LikeNew = 2,
    Good = 3,
    Fair = 4
}