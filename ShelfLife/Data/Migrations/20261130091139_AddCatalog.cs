using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShelfLife.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Isbn = table.Column<string>(type: "varchar(13)", unicode: false, maxLength: 13, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CoverImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BookId);
                    table.CheckConstraint("CK_Books_Isbn", "LEN([Isbn]) IN (10, 13) AND [Isbn] NOT LIKE '%[^0-9]%'");
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookListings",
                columns: table => new
                {
                    BookListingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    Condition = table.Column<byte>(type: "tinyint", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookListings", x => x.BookListingId);
                    table.CheckConstraint("CK_BookListings_Condition", "[Condition] BETWEEN 1 AND 4");
                    table.CheckConstraint("CK_BookListings_Price", "[Price] > 0");
                    table.CheckConstraint("CK_BookListings_Stock", "[StockQuantity] >= 0");
                    table.ForeignKey(
                        name: "FK_BookListings_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Escape into a story", "Fiction" },
                    { 2, "A little more perspective", "Non-Fiction" },
                    { 3, "Learn more, spend less", "Textbooks" },
                    { 4, "Your study companions", "Study Guides" },
                    { 5, "Big worlds for little readers", "Children's Books" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Author", "CategoryId", "CoverImageUrl", "CreatedAt", "Description", "IsActive", "Isbn", "Title" },
                values: new object[,]
                {
                    { 1, "James Clear", 2, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "How small daily habits add up to big changes in how you live and work.", true, "9780735211292", "Atomic Habits" },
                    { 2, "Héctor García & Francesc Miralles", 2, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "A short look at the Japanese idea of finding purpose in everyday life.", true, "9780143130727", "Ikigai" },
                    { 3, "Matt Haig", 1, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "A novel about second chances and the lives we might have lived.", true, "9780525559474", "The Midnight Library" },
                    { 4, "Harper Lee", 1, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "A classic novel about justice and growing up in the American South.", true, "9780061120084", "To Kill a Mockingbird" },
                    { 5, "Jane Austen", 1, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "The classic story of Elizabeth Bennet and Mr Darcy.", true, "9780141439518", "Pride and Prejudice" },
                    { 6, "John Green", 2, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Essays that review parts of the human-centred planet on a five-star scale.", true, "9780525555216", "The Anthropocene Reviewed" },
                    { 7, "Robert C. Martin", 3, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Practical guidance on writing readable, maintainable software.", true, "9780132350884", "Clean Code" },
                    { 8, "Joshua Bloch", 3, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Best practices for writing better Java programs.", true, "9780134685991", "Effective Java" },
                    { 9, "J. K. Rowling", 5, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Harry's fourth year at Hogwarts and the Triwizard Tournament.", true, "9780439139601", "Harry Potter and the Goblet of Fire" },
                    { 10, "Homer", 4, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "The epic journey of Odysseus home after the Trojan War.", true, "9780140268867", "The Odyssey" },
                    { 11, "Paulo Coelho", 1, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "A shepherd's journey in search of treasure and purpose.", true, "9780062315007", "The Alchemist" },
                    { 12, "Yuval Noah Harari", 2, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), "A brief history of humankind, from early humans to today.", true, "9780062316097", "Sapiens" }
                });

            migrationBuilder.InsertData(
                table: "BookListings",
                columns: new[] { "BookListingId", "BookId", "Condition", "IsActive", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, (byte)3, true, 12.90m, 6 },
                    { 2, 1, (byte)2, true, 15.90m, 2 },
                    { 3, 1, (byte)1, true, 21.90m, 5 },
                    { 4, 1, (byte)4, true, 10.90m, 0 },
                    { 5, 2, (byte)3, true, 9.50m, 5 },
                    { 6, 2, (byte)1, true, 18.90m, 8 },
                    { 7, 3, (byte)3, true, 8.90m, 4 },
                    { 8, 3, (byte)1, true, 17.90m, 10 },
                    { 9, 4, (byte)3, true, 7.50m, 3 },
                    { 10, 4, (byte)1, true, 16.90m, 6 },
                    { 11, 5, (byte)3, true, 6.90m, 7 },
                    { 12, 5, (byte)4, true, 4.90m, 2 },
                    { 13, 5, (byte)1, true, 15.90m, 5 },
                    { 14, 6, (byte)3, true, 11.90m, 4 },
                    { 15, 6, (byte)1, true, 22.90m, 3 },
                    { 16, 7, (byte)3, true, 22.90m, 2 },
                    { 17, 7, (byte)2, true, 26.90m, 1 },
                    { 18, 7, (byte)1, true, 39.90m, 4 },
                    { 19, 8, (byte)3, true, 25.90m, 3 },
                    { 20, 8, (byte)1, true, 34.90m, 5 },
                    { 21, 9, (byte)3, true, 9.90m, 6 },
                    { 22, 9, (byte)1, true, 19.90m, 7 },
                    { 23, 10, (byte)3, true, 8.50m, 5 },
                    { 24, 10, (byte)1, true, 17.50m, 4 },
                    { 25, 11, (byte)3, true, 7.90m, 8 },
                    { 26, 11, (byte)1, true, 16.90m, 9 },
                    { 27, 12, (byte)3, true, 13.90m, 4 },
                    { 28, 12, (byte)1, true, 22.90m, 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookListings_BookId_Condition",
                table: "BookListings",
                columns: new[] { "BookId", "Condition" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_Author",
                table: "Books",
                column: "Author");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Isbn",
                table: "Books",
                column: "Isbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_Title",
                table: "Books",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookListings");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
