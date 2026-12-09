using System.ComponentModel.DataAnnotations;

namespace ShelfLife.Models;

// One line in a customer's bag: which copy (listing) and how many.
// The price is NOT stored here on purpose: the bag always shows today's price,
// and checkout checks the price and stock again.
public class CartItem
{
    public int CartItemId { get; set; }

    // Owner of the bag (AspNetUsers.Id). Every query filters by this, so
    // customers can never see or change someone else's bag.
    [Required]
    public string UserId { get; set; } = string.Empty;

    public int BookListingId { get; set; }
    public BookListing Listing { get; set; } = null!;

    [Range(1, CartRules.MaxQuantityPerLine)]
    public int Quantity { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
