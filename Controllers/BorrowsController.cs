using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC.Interfaces;
using MVC.Models;

namespace MVC.Controllers
{
    [Authorize]
    public class BorrowsController : Controller
    {
        private readonly IBorrowService _borrowService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BorrowsController(IBorrowService borrowService, UserManager<ApplicationUser> userManager)
        {
            _borrowService = borrowService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var borrows = await _borrowService.GetAllBorrowsAsync();
                return View(borrows);
            }
            else
            {
                var user = await _userManager.GetUserAsync(User);
                var borrows = await _borrowService.GetBorrowsByUserIdAsync(user!.Id);
                return View(borrows);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int bookId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var success = await _borrowService.BorrowBookAsync(user.Id, bookId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Book is not available or out of stock.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            TempData["SuccessMessage"] = "Book borrowed successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Return(int id)
        {
            var success = await _borrowService.ReturnBookAsync(id);
            if (!success)
            {
                TempData["ErrorMessage"] = "Book could not be returned.";
            }
            else
            {
                TempData["SuccessMessage"] = "Book returned successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
