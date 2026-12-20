namespace Maktabti
{
    public interface IHomeRepository
    {
        Task<IEnumerable<Book>> GetBooks(string sTerm = "", int genreId = 0);
        Task<IEnumerable<Genre>> Genres();
        Task<Book?> GetBook(int id);
        Task<List<Book>> GetRelatedBooks(Book book);
    }
}