using Microsoft.AspNetCore.Mvc;
using IceCreamParlour.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace IceCreamParlour.Controllers
{
    public class AccountController : Controller
    {
        private readonly IceCreamDbContext _context;

        public AccountController(IceCreamDbContext context)
        {
            _context = context;
        }

        // ================= REGISTER =================

        [HttpGet]
        public IActionResult Register()
        {
            // Agar already login hai
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = model.User;
            var payment = model.Payment;

            // Email already exist check
            bool exists = await _context.Users.AnyAsync(u => u.Email == user.Email);
            if (exists)
            {
                ViewBag.Error = "Email already registered";
                return View(model);
            }

            // 🔹 Payment validation (sirf 15 ya 150 allow)
            if (payment.PaymentAmount != 15 && payment.PaymentAmount != 150)
            {
                ViewBag.Error = "Invalid payment amount";
                return View(model);
            }

            // User ko save karo (PaymentAmount set karo)
            user.PaymentAmount = payment.PaymentAmount;  // Yeh line User table mein PaymentAmount save karegi
            user.Role = "User"; // default
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Payment record bana kar link karo
            payment.UserId = user.UserId;  // Newly created user's ID
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // Auto login after register
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "Home");
        }

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", user.Role);

            // Admin redirect
            if (user.Role == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Index", "Home");
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}    