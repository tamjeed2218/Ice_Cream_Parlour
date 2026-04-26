using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    public class OrderController : Controller
    {
        private readonly IceCreamDbContext _context;

        public OrderController(IceCreamDbContext context)
        {
            _context = context;
        }

        // 🧾 ORDER FORM (GET)
        // ✅ Ab sab log Form dekh sakte hain
        public async Task<IActionResult> PlaceOrder(int bookId)
        {
            // Yahan se Redirect wali line hata di hai
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return NotFound();

            Order order = new Order
            {
                BookId = book.BookId,
                Cost = book.Price
            };

            return View(order);
        }

        // 💳 ORDER SUBMIT (POST)
        // ❌ Order submit karte waqt Login zaroori hai
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(Order order)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            // Jab user "Confirm Order" button dabaye tab check karein
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(order);

            // 🔐 Simple payment validation
            if (string.IsNullOrEmpty(order.CardNumber) || order.CardNumber.Length != 16 ||
                string.IsNullOrEmpty(order.CVV) || order.CVV.Length != 3)
            {
                ModelState.AddModelError("", "Invalid card details");
                return View(order);
            }

            order.UserId = userId;
            order.Status = "Paid";

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction("Success");
        }

        // ✅ ORDER SUCCESS
        public IActionResult Success()
        {
            // Isse bhi check hata diya taaki success page bina issue ke dikhe
            return View();
        }

        // 👑 ADMIN — VIEW ORDERS
        public async Task<IActionResult> Manage()
        {
            // Security for Admin
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Home");

            var orders = await _context.Orders.ToListAsync();
            return View(orders);
        }

        // 👑 ADMIN — UPDATE STATUS
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Home");

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction("Manage");
        }
    }
}