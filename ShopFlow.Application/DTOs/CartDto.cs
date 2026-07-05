namespace ShopFlow.Application.DTOs;


public class AddToCartDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
public class UpdateCartItemDto
{
    public int Quantity { get; set; }
}
public class CartItemResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }         
}