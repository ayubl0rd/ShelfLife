using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShelfLife.Models;

namespace ShelfLife.Data;

// The EF Core "bridge" between our C# classes and SQL Server.
// IdentityDbContext already contains the AspNetUsers / AspNetRoles tables.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Each DbSet becomes a table.
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookListing> BookListings => Set<BookListing>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Must run first: it configures all the Identity tables.
        base.OnModelCreating(builder);

        // ---------- Categories ----------
        builder.Entity<Category>(entity =>
        {
            // Business rule: category names must be unique.
            entity.HasIndex(c => c.Name).IsUnique();
        });

        // ---------- Books ----------
        builder.Entity<Book>(entity =>
        {
            // ISBN is digits only, so store it as varchar(13) instead of nvarchar.
            entity.Property(b => b.Isbn).HasMaxLength(13).IsUnicode(false);
            entity.HasIndex(b => b.Isbn).IsUnique();

            // Speeds up search by title / author.
            entity.HasIndex(b => b.Title);
            entity.HasIndex(b => b.Author);

            // A category cannot be deleted while books still use it.
            entity.HasOne(b => b.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(b => b.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Database-level safety net: ISBN must be 10 or 13 digits.
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Books_Isbn",
                "LEN([Isbn]) IN (10, 13) AND [Isbn] NOT LIKE '%[^0-9]%'"));
        });

        // ---------- BookListings ----------
        builder.Entity<BookListing>(entity =>
        {
            // Money: decimal(10,2), never float.
            entity.Property(l => l.Price).HasPrecision(10, 2);

            // One listing per condition per book (e.g. only one "Good" Atomic Habits).
            entity.HasIndex(l => new { l.BookId, l.Condition }).IsUnique();

            // A book cannot be deleted while it still has listings.
            entity.HasOne(l => l.Book)
                  .WithMany(b => b.Listings)
                  .HasForeignKey(l => l.BookId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Database-level safety nets for the report's validation rules.
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_BookListings_Price", "[Price] > 0");
                t.HasCheckConstraint("CK_BookListings_Stock", "[StockQuantity] >= 0");
                t.HasCheckConstraint("CK_BookListings_Condition", "[Condition] BETWEEN 1 AND 4");
            });
        });

        // ---------- CartItems ----------
        builder.Entity<CartItem>(entity =>
        {
            // One line per copy per customer: adding the same copy again increases the quantity.
            entity.HasIndex(c => new { c.UserId, c.BookListingId }).IsUnique();

            // Deleting a user also deletes their bag.
            entity.HasOne<ApplicationUser>()
                  .WithMany()
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // A listing that is in someone's bag cannot be deleted (it is deactivated instead).
            entity.HasOne(c => c.Listing)
                  .WithMany()
                  .HasForeignKey(c => c.BookListingId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_CartItems_Quantity", $"[Quantity] BETWEEN 1 AND {CartRules.MaxQuantityPerLine}"));
        });

        // ---------- Orders ----------
        builder.Entity<Order>(entity =>
        {
            // Order number made by SQL Server from the id: 42 -> "SL-000042". Because the database
            // calculates it, two customers checking out at the same moment can never get the same number.
            entity.Property(o => o.OrderNumber)
                  .HasMaxLength(20)
                  .IsUnicode(false)
                  .HasComputedColumnSql("'SL-' + RIGHT('000000' + CAST([OrderId] AS varchar(10)), 6)", stored: true);
            entity.HasIndex(o => o.OrderNumber).IsUnique();

            entity.HasIndex(o => new { o.UserId, o.CreatedAt });   // "My orders", newest first
            entity.HasIndex(o => o.Status);                        // admin order list

            entity.Property(o => o.Subtotal).HasPrecision(10, 2);
            entity.Property(o => o.DeliveryFee).HasPrecision(10, 2);
            entity.Property(o => o.Total).HasPrecision(10, 2);
            entity.Property(o => o.ShipPostalCode).HasMaxLength(6).IsFixedLength().IsUnicode(false);

            // Order history must survive, so a user with orders cannot be deleted.
            entity.HasOne<ApplicationUser>()
                  .WithMany()
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Orders_Status", "[Status] BETWEEN 1 AND 5");
                t.HasCheckConstraint("CK_Orders_PaymentMethod", "[PaymentMethod] BETWEEN 1 AND 2");
                t.HasCheckConstraint("CK_Orders_PostalCode", "LEN([ShipPostalCode]) = 6 AND [ShipPostalCode] NOT LIKE '%[^0-9]%'");
                t.HasCheckConstraint("CK_Orders_Total", "[Total] = [Subtotal] + [DeliveryFee]");
            });
        });

        builder.Entity<OrderItem>(entity =>
        {
            entity.Property(i => i.UnitPrice).HasPrecision(10, 2);

            // Deleting an order deletes its lines.
            entity.HasOne(i => i.Order)
                  .WithMany(o => o.Items)
                  .HasForeignKey(i => i.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);

            // A listing that was ever ordered can't be deleted (it is deactivated instead).
            entity.HasOne(i => i.Listing)
                  .WithMany()
                  .HasForeignKey(i => i.BookListingId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => new { i.OrderId, i.BookListingId }).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] >= 1");
                t.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] > 0");
            });
        });

        // ---------- Reviews ----------
        builder.Entity<Review>(entity =>
        {
            // One review per customer per book (report rule), enforced by SQL Server too.
            entity.HasIndex(r => new { r.BookId, r.UserId }).IsUnique();

            entity.Property(r => r.Comment).HasMaxLength(ReviewRules.MaxCommentLength);

            entity.HasOne(r => r.Book)
                  .WithMany(b => b.Reviews)
                  .HasForeignKey(r => r.BookId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Users are never deleted (they are locked instead), so their reviews stay.
            entity.HasOne<ApplicationUser>()
                  .WithMany()
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Reviews_Rating", $"[Rating] BETWEEN {ReviewRules.MinRating} AND {ReviewRules.MaxRating}"));
        });

        // ---------- Demo data ----------
        builder.Entity<Category>().HasData(CatalogSeed.Categories);
        builder.Entity<Book>().HasData(CatalogSeed.Books);
        builder.Entity<BookListing>().HasData(CatalogSeed.Listings);
    }
}
