using BookStore.Models;
using BookStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? search,
            string? sortOrder,
            string? category)
        {
            IQueryable<Book> books = _context.Books;

            if (!string.IsNullOrWhiteSpace(search))
            {
                books = books.Where(b =>
                    b.Title.Contains(search) ||
                    b.Author.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                books = books.Where(b => b.Category == category);
            }

            switch (sortOrder)
            {
                case "price_asc":
                    books = books.OrderBy(b => b.Price);
                    break;

                case "price_desc":
                    books = books.OrderByDescending(b => b.Price);
                    break;

                case "name_asc":
                    books = books.OrderBy(b => b.Title);
                    break;

                case "name_desc":
                    books = books.OrderByDescending(b => b.Title);
                    break;

                default:
                    books = books.OrderBy(b => b.Id);
                    break;
            }

            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.Category = category;

            var bookList = await books.ToListAsync();

            return View(bookList);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}