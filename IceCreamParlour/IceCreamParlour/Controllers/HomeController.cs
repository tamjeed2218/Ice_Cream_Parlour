using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using IceCreamParlour.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace IceCreamParlour.Controllers
{
    public class HomeController : Controller
    {
        private readonly IceCreamDbContext _context;

        public HomeController(IceCreamDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 🏠 MAIN HOME PAGE (Index)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? role = HttpContext.Session.GetString("Role");

            ViewBag.IsLoggedIn = userId != null;
            ViewBag.IsAdmin = role == "Admin";

            // 1️⃣ FREE RECIPES
            ViewBag.FreeRecipes = await _context.Recipes
                .Where(r => r.IsApproved && r.IsFree)
                .OrderByDescending(r => r.Id)
                .Take(3)
                .ToListAsync();

            // 2️⃣ PREMIUM / FAMOUS RECIPES
            ViewBag.PremiumRecipes = await _context.Recipes
                .Where(r => r.IsApproved && !r.IsFree)
                .OrderByDescending(r => r.Id)
                .Take(3)
                .ToListAsync();

            // 3️⃣ FIXED: FEEDBACKS (Naming it 'Feedbacks' for better View compatibility)
            ViewBag.Feedbacks = await _context.Feedbacks
                .Where(f => f.IsApproved)
                .OrderByDescending(f => f.CreatedAt)
                .Take(6)
                .ToListAsync();

            return View();
        }

        // ==========================================
        // ✍️ FEEDBACK SUBMISSION (Post)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                feedback.CreatedAt = DateTime.Now;
                feedback.IsApproved = false; // Admin approval pending

                _context.Feedbacks.Add(feedback);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Thank you! Your feedback is sent for review. 🍨";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        // ==========================================
        // 🛠️ ADMIN FEEDBACK ACTIONS (Required for Approval)
        // ==========================================

        // Is function se Admin feedback ko Approve ya Unapprove kar sakta hai
        public async Task<IActionResult> ToggleFeedbackApproval(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
            {
                return NotFound();
            }

            feedback.IsApproved = !feedback.IsApproved;
            _context.Update(feedback);
            await _context.SaveChangesAsync();

            TempData["Success"] = feedback.IsApproved ? "Feedback Approved! ✅" : "Feedback Hidden! ❌";
            return RedirectToAction("ManageFeedbacks"); // Apne Admin feedback list page ka naam yahan likhen
        }

        // Is function se Admin feedback delete kar sakta hai
        public async Task<IActionResult> DeleteFeedback(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback != null)
            {
                _context.Feedbacks.Remove(feedback);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Feedback Deleted.";
            }
            return RedirectToAction("ManageFeedbacks");
        }

        // ==========================================
        // 🔓 PUBLIC PAGES (About, Contact, etc.)
        // ==========================================

        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactMessages.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Your message has been received! Mr. A will contact you soon.";
                return RedirectToAction("ContactUs");
            }
            return View("ContactUs", model);
        }

        public async Task<IActionResult> MessageDetails(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg == null)
            {
                return NotFound();
            }

            msg.IsRead = true;
            _context.Update(msg);
            await _context.SaveChangesAsync();

            return View(msg);
        }

        public IActionResult Feedback()
        {
            return View();
        }

        public IActionResult FAQs()
        {
            return View();
        }

        public IActionResult OrderBooks()
        {
            return View();
        }

        public IActionResult AddRecipe()
        {
            return RedirectToAction("Add", "Recipe");
        }
    }
}