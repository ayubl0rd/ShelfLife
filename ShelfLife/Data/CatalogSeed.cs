using ShelfLife.Models;

namespace ShelfLife.Data;

// Demo catalogue data. It is inserted by an EF Core migration, so every team
// member who runs Update-Database gets exactly the same categories, books and listings.
// IDs are fixed on purpose: EF Core seed data (HasData) needs explicit primary keys.
public static class CatalogSeed
{
    private static readonly DateTime SeedDate = new(2026, 11, 23, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Category[] Categories =
    [
        new() { CategoryId = 1, Name = "Fiction",         Description = "Escape into a story" },
        new() { CategoryId = 2, Name = "Non-Fiction",     Description = "A little more perspective" },
        new() { CategoryId = 3, Name = "Textbooks",       Description = "Learn more, spend less" },
        new() { CategoryId = 4, Name = "Study Guides",    Description = "Your study companions" },
        new() { CategoryId = 5, Name = "Children's Books", Description = "Big worlds for little readers" },
    ];

    public static readonly Book[] Books =
    [
        NewBook(1,  "9780735211292", "Atomic Habits", "James Clear", 2,
            "How small daily habits add up to big changes in how you live and work."),
        NewBook(2,  "9780143130727", "Ikigai", "Héctor García & Francesc Miralles", 2,
            "A short look at the Japanese idea of finding purpose in everyday life."),
        NewBook(3,  "9781786892737", "The Midnight Library", "Matt Haig", 1,
            "A novel about second chances and the lives we might have lived."),
        NewBook(4,  "9780061120084", "To Kill a Mockingbird", "Harper Lee", 1,
            "A classic novel about justice and growing up in the American South."),
        NewBook(5,  "9780141439518", "Pride and Prejudice", "Jane Austen", 1,
            "The classic story of Elizabeth Bennet and Mr Darcy."),
        NewBook(6,  "9780593321201", "The Anthropocene Reviewed", "John Green", 2,
            "Essays that review parts of the human-centred planet on a five-star scale."),
        NewBook(7,  "9780132350884", "Clean Code", "Robert C. Martin", 3,
            "Practical guidance on writing readable, maintainable software."),
        NewBook(8,  "9780134685991", "Effective Java", "Joshua Bloch", 3,
            "Best practices for writing better Java programs."),
        NewBook(9,  "9780439139601", "Harry Potter and the Goblet of Fire", "J. K. Rowling", 5,
            "Harry's fourth year at Hogwarts and the Triwizard Tournament."),
        NewBook(10, "9780140449136", "The Odyssey", "Homer", 4,
            "The epic journey of Odysseus home after the Trojan War."),
        NewBook(11, "9780062315007", "The Alchemist", "Paulo Coelho", 1,
            "A shepherd's journey in search of treasure and purpose."),
        NewBook(12, "9780099590088", "Sapiens", "Yuval Noah Harari", 2,
            "A brief history of humankind, from early humans to today."),
    ];

    public static readonly BookListing[] Listings =
    [
        // Atomic Habits has all four conditions (matches the Book Details design).
        // Fair has 0 stock so the "Sold Out" label can be tested.
        L(1,  1, BookCondition.Good,     12.90m, 6),
        L(2,  1, BookCondition.LikeNew,  15.90m, 2),   // Low Stock
        L(3,  1, BookCondition.New,      21.90m, 5),
        L(4,  1, BookCondition.Fair,     10.90m, 0),   // Sold Out
        L(5,  2, BookCondition.Good,      9.50m, 5),
        L(6,  2, BookCondition.New,      18.90m, 8),
        L(7,  3, BookCondition.Good,      8.90m, 4),
        L(8,  3, BookCondition.New,      17.90m, 10),
        L(9,  4, BookCondition.Good,      7.50m, 3),   // Low Stock
        L(10, 4, BookCondition.New,      16.90m, 6),
        L(11, 5, BookCondition.Good,      6.90m, 7),
        L(12, 5, BookCondition.Fair,      4.90m, 2),
        L(13, 5, BookCondition.New,      15.90m, 5),
        L(14, 6, BookCondition.Good,     11.90m, 4),
        L(15, 6, BookCondition.New,      22.90m, 3),
        L(16, 7, BookCondition.Good,     22.90m, 2),
        L(17, 7, BookCondition.LikeNew,  26.90m, 1),   // last copy: good for testing checkout later
        L(18, 7, BookCondition.New,      39.90m, 4),
        L(19, 8, BookCondition.Good,     25.90m, 3),
        L(20, 8, BookCondition.New,      34.90m, 5),
        L(21, 9, BookCondition.Good,      9.90m, 6),
        L(22, 9, BookCondition.New,      19.90m, 7),
        L(23, 10, BookCondition.Good,     8.50m, 5),
        L(24, 10, BookCondition.New,     17.50m, 4),
        L(25, 11, BookCondition.Good,     7.90m, 8),
        L(26, 11, BookCondition.New,     16.90m, 9),
        L(27, 12, BookCondition.Good,    13.90m, 4),
        L(28, 12, BookCondition.New,     22.90m, 6),
    ];

    private static Book NewBook(int id, string isbn, string title, string author, int categoryId, string description) => new()
    {
        BookId = id,
        Isbn = isbn,
        Title = title,
        Author = author,
        CategoryId = categoryId,
        Description = description,
        CoverImageUrl = $"/images/covers/{isbn}.jpg",   // files live in wwwroot/images/covers
        IsActive = true,
        CreatedAt = SeedDate
    };

    private static BookListing L(int id, int bookId, BookCondition condition, decimal price, int stock) => new()
    {
        BookListingId = id,
        BookId = bookId,
        Condition = condition,
        Price = price,
        StockQuantity = stock,
        IsActive = true
    };
}
