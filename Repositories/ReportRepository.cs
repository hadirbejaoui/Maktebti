using Microsoft.EntityFrameworkCore;

namespace BookShoppingCartMvcUI.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;
    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TopNSoldBookModel>> GetTopNSellingBooksByDate(DateTime startDate, DateTime endDate)
    {
        var top = await _context.OrderDetails
            .Where(d => d.Order.CreateDate >= startDate && d.Order.CreateDate < endDate && !d.Order.IsDeleted
                && d.Order.OrderStatus.StatusName != Constants.OrderStatuses.Cancelled)
            .GroupBy(d => new { d.BookId, d.Book.BookName, d.Book.AuthorName })
            .Select(g => new { g.Key.BookName, g.Key.AuthorName, Total = g.Sum(d => d.Quantity) })
            .OrderByDescending(x => x.Total)
            .Take(5)
            .ToListAsync();
        return top.Select(x => new TopNSoldBookModel(x.BookName!, x.AuthorName!, x.Total));
    }

}

public interface IReportRepository
{
    Task<IEnumerable<TopNSoldBookModel>> GetTopNSellingBooksByDate(DateTime startDate, DateTime endDate);
}