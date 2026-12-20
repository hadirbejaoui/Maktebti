using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookShoppingCartMvcUI.Repositories
{
    public class UserOrderRepository : IUserOrderRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager;


        public UserOrderRepository(ApplicationDbContext db,
            UserManager<IdentityUser> userManager,
             IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        public async Task ChangeOrderStatus(UpdateOrderStatusModel data)
        {
            // serializable: two simultaneous cancellations must not restock twice
            using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var order = await _db.Orders
                .Include(o => o.OrderStatus)
                .Include(o => o.OrderDetail)
                .FirstOrDefaultAsync(o => o.Id == data.OrderId)
                ?? throw new InvalidOperationException($"Order {data.OrderId} was not found.");
            var target = await _db.orderStatuses.FindAsync(data.OrderStatusId)
                ?? throw new InvalidOperationException("Unknown order status.");

            var from = order.OrderStatus.StatusName!;
            var to = target.StatusName!;
            if (from == to)
                return;
            if (!OrderStatuses.CanChange(from, to))
                throw new InvalidOperationException($"An order cannot go from {from} to {to}.");

            if (to == OrderStatuses.Cancelled)
            {
                // put the books back in stock
                foreach (var line in order.OrderDetail)
                {
                    await _db.Stocks
                        .Where(s => s.BookId == line.BookId)
                        .ExecuteUpdateAsync(set => set.SetProperty(s => s.Quantity, s => s.Quantity + line.Quantity));
                }
            }
            order.OrderStatusId = target.Id;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return await _db.Orders.FindAsync(id);
        }

        public async Task<IEnumerable<OrderStatus>> GetOrderStatuses()
        {
            return await _db.orderStatuses.ToListAsync();
        }

        public async Task TogglePaymentStatus(int orderId)
        {
            var order = await _db.Orders.Include(o => o.OrderStatus).FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                throw new InvalidOperationException($"order withi id:{orderId} does not found");
            }
            if (!order.IsPaid && order.OrderStatus.StatusName == OrderStatuses.Cancelled)
                throw new InvalidOperationException("A cancelled order cannot be marked as paid.");
            order.IsPaid = !order.IsPaid;
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Order>> UserOrders(bool getAll = false)
        {
            var orders = _db.Orders
                           .Include(x => x.OrderStatus)
                           .Include(x => x.OrderDetail)
                           .ThenInclude(x => x.Book)
                           .ThenInclude(x => x.Genre)
                           .OrderByDescending(x => x.CreateDate)
                           .AsQueryable();
            if (!getAll)
            {
                var userId = GetUserId();
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User is not logged-in");
                orders = orders.Where(a => a.UserId == userId);
                return await orders.ToListAsync();
            }

            return await orders.ToListAsync();
        }

        private string GetUserId()
        {
            var principal = _httpContextAccessor.HttpContext.User;
            string userId = _userManager.GetUserId(principal);
            return userId;
        }
    }
}
