namespace ShelfLife.Models;

public static class ReviewRules
{
    public const int MinRating = 1;
    public const int MaxRating = 5;
    public const int MaxCommentLength = 500;

    public static bool IsValidRating(int rating) => rating is >= MinRating and <= MaxRating;

    // Shown on reviews: "Alice T." (first name + first letter of the last name), never the email.
    public static string ShortName(string? fullName)
    {
        var parts = (fullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "A ShelfLife reader",
            1 => parts[0],
            _ => $"{parts[0]} {char.ToUpperInvariant(parts[^1][0])}."
        };
    }
}

// Results of review actions, shown by NoticeBanner after a redirect (?notice=review-saved).
public enum ReviewNotice
{
    Saved,
    Updated,
    Deleted,
    NotEligible,
    InvalidRating,
    CommentTooLong,
    TryAgain,
    NotFound
}

public static class ReviewNoticeExtensions
{
    public static bool IsError(this ReviewNotice notice) =>
        notice is not (ReviewNotice.Saved or ReviewNotice.Updated or ReviewNotice.Deleted);

    public static string Message(this ReviewNotice notice) => notice switch
    {
        ReviewNotice.Saved => "Thank you! Your review is now on the book's page.",
        ReviewNotice.Updated => "Your review has been updated.",
        ReviewNotice.Deleted => "Your review has been deleted.",
        ReviewNotice.NotEligible => "You can review a book once an order with it has been delivered to you.",
        ReviewNotice.InvalidRating => "Please choose a rating from 1 to 5 stars.",
        ReviewNotice.CommentTooLong => $"Your comment can be at most {ReviewRules.MaxCommentLength} characters.",
        ReviewNotice.TryAgain => "Something changed while saving. Please try again.",
        ReviewNotice.NotFound => "That review no longer exists.",
        _ => string.Empty
    };

    public static string ToCode(this ReviewNotice notice) => notice switch
    {
        ReviewNotice.Saved => "review-saved",
        ReviewNotice.Updated => "review-updated",
        ReviewNotice.Deleted => "review-deleted",
        ReviewNotice.NotEligible => "review-not-eligible",
        ReviewNotice.InvalidRating => "review-invalid-rating",
        ReviewNotice.CommentTooLong => "review-too-long",
        ReviewNotice.TryAgain => "review-try-again",
        _ => "review-not-found"
    };

    public static ReviewNotice? FromCode(string? code) =>
        Enum.GetValues<ReviewNotice>().Cast<ReviewNotice?>().FirstOrDefault(n => n!.Value.ToCode() == code);
}
