

using Microsoft.EntityFrameworkCore;

namespace Maktabti.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly ApplicationDbContext _db;

        public HomeRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Genre>> Genres()
        {
            return await _db.Genres.ToListAsync();
        }
        public async Task<Book?> GetBook(int id) =>
            await _db.Books.Include(b => b.Genre).Include(b => b.Stock).FirstOrDefaultAsync(b => b.Id == id);

        // other books of the same genre
        public async Task<List<Book>> GetRelatedBooks(Book book) =>
            await _db.Books.Where(b => b.GenreId == book.GenreId && b.Id != book.Id)
                .OrderBy(b => b.BookName)
                .Take(5)
                .ToListAsync();

        public async Task<IEnumerable<Book>> GetBooks(string sTerm = "", int genreId = 0)
        {
            sTerm = sTerm?.Trim().ToLower() ?? "";
            IEnumerable<Book> books = await (from book in _db.Books
                         join genre in _db.Genres
                         on book.GenreId equals genre.Id
                         join stock in _db.Stocks
                         on book.Id equals stock.BookId
                         into book_stocks
                         from bookWithStock in book_stocks.DefaultIfEmpty()
                         where string.IsNullOrWhiteSpace(sTerm) || (book != null && book.BookName!.ToLower().Contains(sTerm) || book.AuthorName!.ToLower().Contains(sTerm))
                         select new Book
                         {
                             Id = book.Id,
                             Image = book.Image,
                             AuthorName = book.AuthorName,
                             BookName = book.BookName,
                             GenreId = book.GenreId,
                             Price = book.Price,
                             GenreName = genre.GenreName,
                             Quantity=bookWithStock==null? 0:bookWithStock.Quantity
                         }
                         ).ToListAsync();
            if (genreId > 0)
            {

                books = books.Where(a => a.GenreId == genreId).ToList();
            }
            return books;

        }
    }
}
