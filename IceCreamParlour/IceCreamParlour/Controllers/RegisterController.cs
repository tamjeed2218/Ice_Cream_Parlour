using IceCreamParlour.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IceCreamParlour.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IceCreamDbContext _context;

        public RegisterController(IceCreamDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            user.Role = "USER";
            user.CreatedAt = DateTime.Now;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();   // ✅ works now

            return RedirectToAction("Index", "Login");
        }
    }
}
