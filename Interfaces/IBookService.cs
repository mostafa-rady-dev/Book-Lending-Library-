using MVC.Models;

namespace MVC.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync(string? searchTerm = null, int? categoryId = null);
        Task<Book?> GetBookByIdAsync(int id);
        Task AddBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);
        Task<bool> IsIsbnUniqueAsync(string isbn, int? excludeBookId = null);
    }
}
