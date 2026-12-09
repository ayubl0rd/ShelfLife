using System.ComponentModel.DataAnnotations;

namespace ShelfLife.Models;

// A shelf/category such as Fiction or Textbooks.
public class Category
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(50, ErrorMessage = "Category name cannot be longer than 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    // Navigation: all books in this category.
    public ICollection<Book> Books { get; set; } = new List<Book>();
}