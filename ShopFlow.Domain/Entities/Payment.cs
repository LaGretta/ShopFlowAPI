using ShopFlow.Domain.Enums;

namespace ShopFlow.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public string Method { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}