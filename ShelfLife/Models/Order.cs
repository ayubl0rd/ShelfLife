using System.ComponentModel.DataAnnotations;

namespace ShelfLife.Models;

// Order statuses from the report: Pending -> Paid -> Shipped -> Delivered, plus Cancelled.
public enum OrderStatus : byte
{
    Pending = 1,
    Paid = 2,
    Shipped = 3,
    Delivered = 4,
    Cancelled = 5
}

// Simulated payments only. No card or bank details are ever asked for or stored.
public enum PaymentMethod : byte
{
    SimulatedCard = 1,
    SimulatedPayNow = 2
}

public class Order
{
    public int OrderId { get; set; }

    // Calculated by SQL Server from OrderId, e.g. "SL-000042" (see ApplicationDbContext).
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }

    // Money is stored at the moment of purchase, so order history never changes later.
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }

    // Delivery address (Singapore only).
    [Required, StringLength(100)] public string ShipFullName { get; set; } = string.Empty;
    [Required, StringLength(200)] public string ShipStreet { get; set; } = string.Empty;
    [StringLength(20)] public string? ShipUnit { get; set; }
    [Required, RegularExpression(@"^\d{6}$")] public string ShipPostalCode { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}

// One line of an order. Title, condition and price are COPIED at purchase time ("snapshots"),
// so editing or hiding a book later never changes what the customer actually bought or paid.
public class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int BookListingId { get; set; }
    public BookListing Listing { get; set; } = null!;

    [StringLength(200)] public string TitleSnapshot { get; set; } = string.Empty;
    public BookCondition ConditionSnapshot { get; set; }
    public decimal UnitPrice { get; set; }      // the price actually paid
    public int Quantity { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}
