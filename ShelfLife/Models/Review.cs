using System.ComponentModel.DataAnnotations;

namespace ShelfLife.Models;

// One customer's review of one book (one ISBN, any condition).
// Report rules: only after a Delivered purchase, one per customer per book,
// rating 1-5, comment up to 500 characters. Admins can hide reviews (moderation).
public class Review
{
    public int ReviewId { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    // The author (AspNetUsers.Id). Taken from the login cookie, never from the form.
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Range(ReviewRules.MinRating, ReviewRules.MaxRating)]
    public byte Rating { get; set; }

    [StringLength(ReviewRules.MaxCommentLength)]
    public string? Comment { get; set; }

    // Hidden reviews stay in the database but customers don't see them,
    // and they don't count towards the average rating.
    public bool IsHidden { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
