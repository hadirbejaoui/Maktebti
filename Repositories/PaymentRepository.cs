using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BookShoppingCartMvcUI.Repositories;

public interface IPaymentRepository
{
    Task<PaymentModel> GetPayment(int orderId);
    Task Pay(PaymentModel model);
}

public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<IdentityUser> _userManager;

    public PaymentRepository(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor,
        UserManager<IdentityUser> userManager)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    public async Task<PaymentModel> GetPayment(int orderId)
    {
        var order = await GetPayableOrder(orderId);
        return new PaymentModel
        {
            OrderId = order.Id,
            Amount = order.OrderDetail.Sum(d => d.Quantity * d.UnitPrice)
        };
    }

    public async Task Pay(PaymentModel model)
    {
        var order = await GetPayableOrder(model.OrderId);

        if (!DateTime.TryParseExact(model.Expiry, "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var expiry)
            || expiry.AddMonths(1) <= DateTime.UtcNow)
            throw new InvalidOperationException("This card has expired.");

        var number = model.CardNumber!.Replace(" ", "");
        if (number == TestCards.Declined)
            throw new InvalidOperationException("The payment was declined.");
        if (number != TestCards.Accepted)
            throw new InvalidOperationException("Test mode: use one of the test cards shown below.");

        order.IsPaid = true;
        await _db.SaveChangesAsync();
    }

    // the order must belong to the connected user and still be waiting for an online payment
    private async Task<Order> GetPayableOrder(int orderId)
    {
        var userId = _userManager.GetUserId(_httpContextAccessor.HttpContext!.User);
        var order = await _db.Orders
            .Include(o => o.OrderStatus)
            .Include(o => o.OrderDetail)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId)
            ?? throw new InvalidOperationException("Order not found.");

        if (order.PaymentMethod != nameof(PaymentMethods.Online))
            throw new InvalidOperationException("This order is paid on delivery.");
        if (order.IsPaid)
            throw new InvalidOperationException("This order is already paid.");
        if (order.OrderStatus.StatusName == OrderStatuses.Cancelled)
            throw new InvalidOperationException("This order was cancelled.");
        return order;
    }
}
