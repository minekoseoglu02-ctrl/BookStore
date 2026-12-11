using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Models;
using System.Security.Claims;

namespace BookStore.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Sipariş oluşturma formu
        [HttpGet]
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cartJson = HttpContext.Session.GetString(
                "Cart_User_" + userId
            );

            if (string.IsNullOrEmpty(cartJson))
            {
                return RedirectToAction("Index", "Cart");
            }

            return View();
        }

        // Siparişi kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string fullName, string address, string phone)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cartKey = "Cart_User_" + userId;

            var cartJson = HttpContext.Session.GetString(cartKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return RedirectToAction("Index", "Cart");
            }

            var cart = System.Text.Json.JsonSerializer
                .Deserialize<List<CartItem>>(cartJson);

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phone))
            {
                ModelState.AddModelError("", "Tüm alanları doldurmalısınız.");
                return View();
            }

            var order = new Order
            {
                UserId = userId!,
                FullName = fullName,
                Address = address,
                Phone = phone,
                OrderDate = DateTime.Now,
                Status = "Beklemede",
                TotalPrice = cart.Sum(x => x.Price * x.Quantity)
            };

            foreach (var item in cart)
            {
                order.OrderItems.Add(new OrderItem
                {
                    BookId = item.BookId,
                    BookTitle = item.Title,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }

            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove(cartKey);

            return RedirectToAction("Success", new { id = order.Id });
        }

        // Sipariş tamamlandı
        public IActionResult Success(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = _context.Orders.FirstOrDefault(
                x => x.Id == id && x.UserId == userId
            );

            if (order == null)
                return NotFound();

            return View(order);
        }

        // Müşterinin sipariş geçmişi
        public IActionResult MyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = _context.Orders
                .Include(x => x.OrderItems)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            return View(orders);
        }
    }
}