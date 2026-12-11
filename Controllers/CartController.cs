using Microsoft.AspNetCore.Mvc;
using BookStore.Data;
using BookStore.Models;
using System.Text.Json;
using System.Security.Claims;

namespace BookStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Her kullanıcıya özel sepet anahtarı
        private string GetCartKey()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

                return "Cart_User_" + userId;
            }

            return "Cart_Guest";
        }

        // Sepeti getir
        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(
                GetCartKey()
            );

            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                   ?? new List<CartItem>();
        }

        // Sepeti kaydet
        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                GetCartKey(),
                JsonSerializer.Serialize(cart)
            );
        }

        // Sepete kitap ekle
        public IActionResult Add(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(
                x => x.BookId == id
            );

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Price = book.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // Sepeti görüntüle
        public IActionResult Index()
        {
            return View(GetCart());
        }

        // Ürün sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            cart.RemoveAll(x => x.BookId == id);

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // Ürün miktarını güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.BookId == id);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }
    }
}