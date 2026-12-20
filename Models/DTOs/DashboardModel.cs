namespace BookShoppingCartMvcUI.Models.DTOs;

public record DashboardModel(
    int OrderCount,
    double Revenue,
    int UnpaidCount,
    int BookCount,
    List<Order> RecentOrders,
    List<StockDisplayModel> LowStock);
