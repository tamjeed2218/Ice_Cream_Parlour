using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly IceCreamDbContext _context;

        public FeedbackController(IceCreamDbContext context)
        {
            _context = context;
        }

        // 📝 FEEDBACK FORM (Everyone)
        public IActionResult Create()
        {
            return View();
        }

        // 📝 FEEDBACK SUBMIT (Everyone)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Feedback feedback)
        {
            if (!ModelState.IsValid)
                return View(feedback);

            feedback.CreatedAt = DateTime.Now;

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return RedirectToAction("Thanks");
        }

        // ✅ THANK YOU PAGE
        public IActionResult Thanks()
        {
            return View();
        }

        // 👑 ADMIN — VIEW FEEDBACKS
        public async Task<IActionResult> Manage()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Home");

            var feedbacks = await _context.Feedbacks
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return View(feedbacks);
        }
    }
}
