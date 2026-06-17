using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC.Interfaces;
using MVC.Models;

namespace MVC.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;

        public BooksController(IBookService bookService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? searchTerm, int? categoryId)
        {
            ViewBag.Categories = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name");
            var books = await _bookService.GetAllBooksAsync(searchTerm, categoryId);
            return View(books);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.CategoryId = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                if (!await _bookService.IsIsbnUniqueAsync(book.ISBN))
                {
                    ModelState.AddModelError("ISBN", "ISBN must be unique.");
                }
                else
                {
                    await _bookService.AddBookAsync(book);
                    return RedirectToAction(nameof(Index));
                }
            }
            ViewBag.CategoryId = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", book.CategoryId);
            return View(book);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            ViewBag.CategoryId = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", book.CategoryId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (!await _bookService.IsIsbnUniqueAsync(book.ISBN, book.Id))
                {
                    ModelState.AddModelError("ISBN", "ISBN must be unique.");
                }
                else
                {
                    await _bookService.UpdateBookAsync(book);
                    return RedirectToAction(nameof(Index));
                }
            }
            ViewBag.CategoryId = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", book.CategoryId);
            return View(book);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookService.DeleteBookAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
