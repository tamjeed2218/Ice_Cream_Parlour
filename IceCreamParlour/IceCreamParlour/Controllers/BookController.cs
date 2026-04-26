using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Models;
using System.Threading.Tasks;

namespace IceCreamParlour.Controllers
{
    public class BookController : Controller
    {
        private readonly IceCreamDbContext _context;

        public BookController(IceCreamDbContext context)
        {
            _context = context;
        }

        // 📚 BOOK LIST (Sari products dikhane ke liye)
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books.ToListAsync();
            return View(books);
        }

        // 🛒 BUY PAGE (Checkout Form - Jahan Null Error aata hai)
        public async Task<IActionResult> Buy(int id)
        {
            // FindAsync use karna zyada fast hota hai Primary Key ke liye
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                // Agar book nahi milti toh wapis list par bhej do error message ke sath
                TempData["Error"] = "Product not found!";
                return RedirectToAction(nameof(Index));
            }

            // Important: Model ko View mein pass karna zaroori hai
            return View(book);
        }

        // 🔍 DETAILS PAGE
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }
    }
}