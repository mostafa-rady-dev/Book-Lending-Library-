using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Controllers
{
    [Authorize]
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PurchasesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Purchases
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            IQueryable<Purchase> query = _context.Purchases
                .Include(p => p.Book)
                .ThenInclude(b => b.Category)
                .Include(p => p.User);

            if (User.IsInRole("Admin"))
            {
                var totalIncome = await _context.Purchases.SumAsync(p => p.PriceAtPurchase);
                ViewBag.TotalIncome = totalIncome;
            }
            else
            {
                query = query.Where(p => p.UserId == user.Id);
            }

            var purchases = await query.OrderByDescending(p => p.PurchaseDate).ToListAsync();

            return View(purchases);
        }

        // POST: Purchases/Buy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(int bookId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound();

            if (book.Quantity <= 0)
            {
                TempData["ErrorMessage"] = "Sorry, this book is currently out of stock and cannot be purchased.";
                return RedirectToAction("Index", "Books");
            }

            // Reduce stock
            book.Quantity -= 1;
            _context.Update(book);

            // Record purchase
            var purchase = new Purchase
            {
                BookId = book.Id,
                UserId = user.Id,
                PriceAtPurchase = book.Price,
                PurchaseDate = DateTime.Now
            };
            
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"You have successfully purchased '{book.Title}' for ${book.Price}!";
            return RedirectToAction(nameof(Index));
        }
    }
}
