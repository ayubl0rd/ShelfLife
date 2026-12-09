using System.ComponentModel.DataAnnotations;

namespace ShelfLife.Models;

// One row per title/ISBN. Price and stock are NOT here:
// they live in BookListing, because one ISBN can be sold in several conditions.
public class Book
{
    public int BookId { get; set; }

    [Required(ErrorMessage = "ISBN is required.")]
    [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "ISBN must contain exactly 10 or 13 digits.")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [StringLength(300)]
    public string? CoverImageUrl { get; set; }

    // Books that already appear in orders are deactivated instead of deleted.
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: the condition-based copies (New, Like New, Good, Fair) of this book.
    public ICollection<BookListing> Listings { get; set; } = new List<BookListing>();

    // Navigation: customer reviews of this book (any condition).
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
