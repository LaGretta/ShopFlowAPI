namespace ShopFlow.Domain.Enums;

public enum OrderStatus
{
    Pending,      // створене, чекає оплати
    Paid,         // оплачене
    Shipped,      // відправлене
    Delivered,    // доставлене
    Cancelled     // скасоване
}