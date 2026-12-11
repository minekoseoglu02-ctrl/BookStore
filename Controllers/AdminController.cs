using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using BookStore.Data;
using BookStore.Models;

namespace BookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // KİTAPLARI LİSTELE
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books.ToListAsync();

            ViewBag.OrderCount = await _context.Orders.CountAsync();

            return View(books);
        }
        // YENİ KİTAP EKLEME SAYFASI
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // YENİ KİTAP KAYDET
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            try
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex)
            {
                return Content("VERİTABANI HATASI: " +
                    ex.InnerException?.Message);
            }
        }

        // KİTAP DÜZENLEME SAYFASI
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                new List<string>
                {
                    "Roman",
                    "Bilim",
                    "Tarih",
                    "Kişisel Gelişim",
                    "Felsefe",
                    "Çocuk",
                    "Edebiyat",
                    "Diğer"
                },
                book.Category
            );

            return View(book);
        }

        // KİTABI GÜNCELLE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    new List<string>
                    {
                        "Roman",
                        "Bilim",
                        "Tarih",
                        "Kişisel Gelişim",
                        "Felsefe",
                        "Çocuk",
                        "Edebiyat",
                        "Diğer"
                    },
                    book.Category
                );

                return View(book);
            }

            try
            {
                _context.Books.Update(book);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex)
            {
                return Content("VERİTABANI HATASI: " +
                    ex.InnerException?.Message);
            }
        }

        // KİTAP SİL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // SİPARİŞLERİ LİSTELE
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(x => x.OrderItems)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // SİPARİŞ DURUMUNU GÜNCELLE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var allowedStatuses = new[]
            {
                "Beklemede",
                "Hazırlanıyor",
                "Kargoya Verildi",
                "Teslim Edildi",
                "İptal Edildi"
            };

            if (!allowedStatuses.Contains(status))
            {
                return BadRequest();
            }

            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction("Orders");
        }
    }
}