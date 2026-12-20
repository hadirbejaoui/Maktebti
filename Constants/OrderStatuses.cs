namespace BookShoppingCartMvcUI.Constants;

// names stored in the OrderStatus table, and the changes allowed between them
public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    public static bool CanChange(string from, string to) => from == to || (from, to) switch
    {
        (Pending, Confirmed) or (Pending, Cancelled) => true,
        (Confirmed, Shipped) or (Confirmed, Cancelled) => true,
        (Shipped, Delivered) or (Shipped, Cancelled) => true,
        _ => false // Delivered and Cancelled are final
    };
}
