using MVC.Models;

namespace MVC.Interfaces
{
    public interface IBorrowService
    {
        Task<IEnumerable<Borrow>> GetAllBorrowsAsync();
        Task<IEnumerable<Borrow>> GetBorrowsByUserIdAsync(string userId);
        Task<Borrow?> GetBorrowByIdAsync(int id);
        Task<bool> BorrowBookAsync(string userId, int bookId);
        Task<bool> ReturnBookAsync(int borrowId);
    }
}
