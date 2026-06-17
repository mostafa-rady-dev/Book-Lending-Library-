using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Interfaces;
using MVC.Models;

namespace MVC.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly ApplicationDbContext _context;

        public BorrowService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Borrow>> GetAllBorrowsAsync()
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrow>> GetBorrowsByUserIdAsync(string userId)
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<Borrow?> GetBorrowByIdAsync(int id)
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> BorrowBookAsync(string userId, int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.Quantity <= 0)
            {
                return false;
            }

            book.Quantity -= 1;

            var borrow = new Borrow
            {
                UserId = userId,
                BookId = bookId,
                BorrowDate = DateTime.Now,
                Status = "Borrowed"
            };

            _context.Borrows.Add(borrow);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ReturnBookAsync(int borrowId)
        {
            var borrow = await _context.Borrows.Include(b => b.Book).FirstOrDefaultAsync(b => b.Id == borrowId);
            if (borrow == null || borrow.Status == "Returned")
            {
                return false;
            }

            borrow.Status = "Returned";
            borrow.ReturnDate = DateTime.Now;

            if (borrow.Book != null)
            {
                borrow.Book.Quantity += 1;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
