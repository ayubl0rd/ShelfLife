namespace ShelfLife.Models;

public static class CartRules
{
    // The report doesn't give a limit, so we chose 10 copies per bag line (see plan 8.9).
    public const int MaxQuantityPerLine = 10;
}

// Result of a bag action. Shown to the user as a short message (see NoticeBanner).
public enum CartNotice
{
    Added,
    Updated,
    Removed,
    NotEnoughStock,
    Unavailable,
    InvalidQuantity,
    NotFound
}

public static class CartNoticeExtensions
{
    public static bool IsError(this CartNotice notice) =>
        notice is CartNotice.NotEnoughStock or CartNotice.Unavailable or CartNotice.InvalidQuantity or CartNotice.NotFound;

    public static string Message(this CartNotice notice) => notice switch
    {
        CartNotice.Added => "Added to your bag.",
        CartNotice.Updated => "Your bag has been updated.",
        CartNotice.Removed => "Removed from your bag.",
        CartNotice.NotEnoughStock => "There are not enough copies available.",
        CartNotice.Unavailable => "Sorry, that copy is no longer available.",
        CartNotice.InvalidQuantity => $"Please choose between 1 and {CartRules.MaxQuantityPerLine} copies.",
        CartNotice.NotFound => "That item is no longer in your bag.",
        _ => string.Empty
    };

    // Short code used in the URL, e.g. ?notice=added
    public static string ToCode(this CartNotice notice) => notice.ToString().ToLowerInvariant();

    public static CartNotice? FromCode(string? code) =>
        Enum.GetValues<CartNotice>().Cast<CartNotice?>().FirstOrDefault(n => n!.Value.ToCode() == code);
}
