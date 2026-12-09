namespace ShelfLife.Models;

// Display text for each condition, used by badges, filters and the Delivery page.
public static class BookConditionExtensions
{
    public static string DisplayName(this BookCondition condition) => condition switch
    {
        BookCondition.New => "New",
        BookCondition.LikeNew => "Like New",
        BookCondition.Good => "Good",
        BookCondition.Fair => "Fair",
        _ => condition.ToString()
    };

    public static string Description(this BookCondition condition) => condition switch
    {
        BookCondition.New => "A new, unread copy.",
        BookCondition.LikeNew => "No marks, with almost no signs of use.",
        BookCondition.Good => "Light wear, with plenty of reading life ahead.",
        BookCondition.Fair => "Visible wear or notes, but still complete.",
        _ => string.Empty
    };

    public static bool IsPreLoved(this BookCondition condition) => condition != BookCondition.New;

    // Text for the small badge on book cards: "NEW" or "PRE-LOVED · GOOD".
    public static string BadgeText(this BookCondition condition) =>
        condition.IsPreLoved() ? $"PRE-LOVED · {condition.DisplayName().ToUpperInvariant()}" : "NEW";

    // URL form used in links and filters, e.g. /books?condition=like-new
    public static string ToSlug(this BookCondition condition) => condition switch
    {
        BookCondition.LikeNew => "like-new",
        _ => condition.ToString().ToLowerInvariant()
    };
}
