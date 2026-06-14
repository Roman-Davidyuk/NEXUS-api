using Domain.OrderItems;
using Domain.Users;

namespace Domain.Orders;

public class Order
{
    public OrderId Id { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public ICollection<OrderItem> OrderItems { get; } = [];

    private Order(OrderId id, UserId userId, decimal totalAmount)
    {
        Id = id;
        UserId = userId;
        TotalAmount = totalAmount;
        Status = "Pending"; 
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Order New(OrderId id, UserId userId, decimal totalAmount) =>
        new(id, userId, totalAmount);

    public void Complete()
    {
        Status = "Completed";
        UpdatedAt = DateTime.UtcNow;
    }

    public void Refund()
    {
        Status = "Refunded";
        UpdatedAt = DateTime.UtcNow;
    }
}