using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShelfLife.Models;

// One sellable copy type of a book: e.g. "Atomic Habits - Good - S$12.90 - 6 in stock".
// A book has at most one listing per condition (enforced by a unique index).
public class BookListing
{
    public int BookListingId { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public BookCondition Condition { get; set; }

    [Range(0.01, 9999.99, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;

    // Stock rule from the report (see StockRules). Calculated, not stored in the database.
    [NotMapped]
    public string StockStatus => StockRules.Describe(StockQuantity);
}
