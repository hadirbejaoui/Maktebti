namespace Maktabti.Models.DTOs;

public record DashboardModel(
    int OrderCount,
    double Revenue,
    int UnpaidCount,
    int BookCount,
    List<UserDisplayModel> Users,
    List<Order> RecentOrders,
    List<StockDisplayModel> LowStock);
