using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Models;
using System.IO;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

// --- MailKit ki Namespaces ---
using MailKit.Net.Smtp;
using MimeKit;
using MailKit.Security;

namespace IceCreamParlour.Controllers
{
    public class AdminController : Controller
    {
        private readonly IceCreamDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public AdminController(IceCreamDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // 🔐 Admin Session Check Helper
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // ==========================================
        // 1️⃣ DASHBOARD
        // ==========================================
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.TotalRecipes = await _context.Recipes.CountAsync();
            ViewBag.PendingRecipes = await _context.Recipes.CountAsync(r => !r.IsApproved);
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalMessages = await _context.ContactMessages.CountAsync();
            ViewBag.PendingFeedbacks = await _context.Feedbacks.CountAsync(f => !f.IsApproved);

            var recipes = await _context.Recipes
                                         .OrderByDescending(r => r.Id)
                                         .ToListAsync();

            return View(recipes);
        }

        // ==========================================
        // 🍦 FEEDBACK MANAGEMENT (New Features)
        // ==========================================

        public async Task<IActionResult> ManageFeedbacks()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var feedbacks = await _context.Feedbacks
                                          .OrderByDescending(f => f.CreatedAt)
                                          .ToListAsync();
            return View(feedbacks);
        }

        // ✅ PostReview: Handle Review Form submissions from Frontend
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostReview(string Name, string Email, string Experience)
        {
            var feedback = new Feedback
            {
                Name = Name,
                Email = Email,
                Message = Experience,
                IsApproved = false,
                CreatedAt = DateTime.Now
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Review submitted for VIP approval!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeedbackApproval(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback != null)
            {
                feedback.IsApproved = !feedback.IsApproved;
                await _context.SaveChangesAsync();
                TempData["Success"] = feedback.IsApproved ? "Feedback is now Live!" : "Feedback is Hidden.";
            }
            return RedirectToAction(nameof(ManageFeedbacks));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFeedback(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback != null)
            {
                _context.Feedbacks.Remove(feedback);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Feedback deleted permanently.";
            }
            return RedirectToAction(nameof(ManageFeedbacks));
        }

        // ==========================================
        // 📩 CONTACT MESSAGES MANAGEMENT
        // ==========================================

        public async Task<IActionResult> ManageContacts()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var msgs = await _context.ContactMessages
                                     .OrderByDescending(m => m.SubmittedDate)
                                     .ToListAsync();
            return View(msgs);
        }

        public async Task<IActionResult> MessageDetails(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg == null) return NotFound();

            if (!msg.IsRead)
            {
                msg.IsRead = true;
                _context.Update(msg);
                await _context.SaveChangesAsync();
            }

            return View("~/Views/Admin/MessageDetails.cshtml", msg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendVipReply(int id, string replyMessage)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var contact = await _context.ContactMessages.FindAsync(id);
            if (contact == null) return NotFound();

            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress("Mr. A's VIP Support", "taharizwan878@gmail.com"));
                email.To.Add(new MailboxAddress(contact.Name, contact.Email));
                email.Subject = "VIP Reply: " + contact.Subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #d4af37; border-radius: 10px;'>
                        <h2 style='color: #2c1e14;'>Mr. A's VIP Parlour</h2>
                        <p>Dear <b>{contact.Name}</b>,</p>
                        <p style='background: #fdfaf5; padding: 15px; border-left: 4px solid #d4af37;'>{replyMessage.Replace("\n", "<br>")}</p>
                        <hr>
                        <p style='font-size: 0.8em; color: #666;'>Thank you for contacting us. We value our VIP customers.</p>
                    </div>"
                };

                email.Body = bodyBuilder.ToMessageBody();

                using (var smtp = new SmtpClient())
                {
                    await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync("taharizwan878@gmail.com", "amocvlqcbffyfmxv");
                    await smtp.SendAsync(email);
                    await smtp.DisconnectAsync(true);
                }

                TempData["Success"] = "VIP Reply sent to " + contact.Email;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Mail delivery failed: " + ex.Message;
            }

            return RedirectToAction("MessageDetails", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                _context.ContactMessages.Remove(msg);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Message deleted successfully!";
            }
            return RedirectToAction(nameof(ManageContacts));
        }

        // ==========================================
        // 📦 ORDER MANAGEMENT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> ManageOrders()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var orders = await (from o in _context.Orders
                                join b in _context.Books on o.BookId equals b.BookId into bookJoin
                                from b in bookJoin.DefaultIfEmpty()
                                orderby o.OrderId descending
                                select new Order
                                {
                                    OrderId = o.OrderId,
                                    BookId = o.BookId,
                                    Name = o.Name,
                                    Email = o.Email,
                                    Address = o.Address,
                                    Contact = o.Contact,
                                    Status = o.Status,
                                    OrderDate = o.OrderDate,
                                    Cost = o.Cost,
                                    PaymentOption = o.PaymentOption,
                                    DeliveryDays = o.DeliveryDays,
                                    Notes = o.Notes,
                                    RecipeTitle = b != null ? b.Title : "Artisanal Book"
                                }).ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOrder(int BookId, string Name, string Email, string Address, string Contact, string PaymentOption, double Cost)
        {
            var order = new Order
            {
                BookId = BookId,
                Name = Name,
                Email = Email,
                Address = Address,
                Contact = Contact,
                PaymentOption = PaymentOption,
                Status = "Pending",
                OrderDate = DateTime.Now,
                DeliveryDays = 3
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["OrderPlaced"] = "Success! Your VIP Order has been recorded.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrder(int OrderId, string Status, string Name, string Email, string Address, int DeliveryDays, string Notes)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var order = await _context.Orders.FindAsync(OrderId);
            if (order != null)
            {
                order.Status = Status;
                order.Name = Name;
                order.Email = Email;
                order.Address = Address;
                order.DeliveryDays = DeliveryDays;
                order.Notes = Notes;

                _context.Update(order);
                await _context.SaveChangesAsync();

                try { await SendVIPEmail(order, $"Order Updated: {Status}"); }
                catch { }
            }
            return RedirectToAction(nameof(ManageOrders));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Order deleted successfully!";
            }
            return RedirectToAction(nameof(ManageOrders));
        }

        private async Task SendVIPEmail(Order order, string subjectLine)
        {
            var book = await _context.Books.FindAsync(order.BookId);
            string bookTitle = book != null ? book.Title : "Artisanal Ice Cream Recipe Book";

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Mr. A's Creamery & Co.", "taharizwan878@gmail.com"));
            email.To.Add(new MailboxAddress(order.Name, order.Email));
            email.Subject = subjectLine;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                <div style='background-color: #fcf8f5; padding: 50px 0; font-family: sans-serif;'>
                    <div style='max-width: 600px; margin: 0 auto; background: #ffffff; border-radius: 12px; overflow: hidden;'>
                        <div style='background: #2c1e14; padding: 40px 20px; text-align: center;'>
                            <h1 style='color: #d4af37; margin: 0;'>Mr. A's VIP Parlour</h1>
                        </div>
                        <div style='padding: 40px;'>
                            <h2 style='text-align: center;'>Order Status: {order.Status}</h2>
                            <p>Dear <b>{order.Name}</b>, your order for <b>{bookTitle}</b> has been updated.</p>
                            <hr>
                            <p><b>Status:</b> {order.Status}</p>
                            <p><b>Delivery:</b> {order.DeliveryDays} Working Days</p>
                            <p><b>Notes:</b> {order.Notes}</p>
                        </div>
                    </div>
                </div>"
            };

            email.Body = bodyBuilder.ToMessageBody();

            using (var smtp = new SmtpClient())
            {
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync("taharizwan878@gmail.com", "amocvlqcbffyfmxv");
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
        }

        // ==========================================
        // 📚 BOOK MANAGEMENT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> ManageBooks()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var books = await _context.Books.ToListAsync();
            return View(books);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBook(Book book, IFormFile cover)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (cover != null && cover.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(cover.FileName);
                string uploadDir = Path.Combine(_hostEnvironment.WebRootPath, "uploads/books");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                string filePath = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await cover.CopyToAsync(stream);
                }
                book.ImagePath = "/uploads/books/" + fileName;
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            TempData["Success"] = "New Book Added!";
            return RedirectToAction(nameof(ManageBooks));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBook(Book model, IFormFile cover)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var existingBook = await _context.Books.FindAsync(model.BookId);
            if (existingBook == null) return NotFound();

            if (cover != null && cover.Length > 0)
            {
                if (!string.IsNullOrEmpty(existingBook.ImagePath))
                {
                    var oldPath = Path.Combine(_hostEnvironment.WebRootPath, existingBook.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(cover.FileName);
                string filePath = Path.Combine(_hostEnvironment.WebRootPath, "uploads/books", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await cover.CopyToAsync(stream);
                }
                existingBook.ImagePath = "/uploads/books/" + fileName;
            }

            existingBook.Title = model.Title;
            existingBook.Description = model.Description;
            existingBook.Price = model.Price;

            _context.Update(existingBook);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageBooks));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                if (!string.IsNullOrEmpty(book.ImagePath))
                {
                    var fullPath = Path.Combine(_hostEnvironment.WebRootPath, book.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
                }
                _context.Orders.RemoveRange(_context.Orders.Where(o => o.BookId == id));
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageBooks));
        }

        // ==========================================
        // 🧁 RECIPE MANAGEMENT
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe, IFormFile ImageFile)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var folderPath = Path.Combine(_hostEnvironment.WebRootPath, "images");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
                var filePath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }
                recipe.ImagePath = "/images/" + fileName;
            }

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> EditRecipe(Recipe model, IFormFile image)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var existingRecipe = await _context.Recipes.FindAsync(model.Id);
            if (existingRecipe == null) return NotFound();

            if (image != null && image.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                string filePath = Path.Combine(_hostEnvironment.WebRootPath, "images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                existingRecipe.ImagePath = "/images/" + fileName;
            }

            existingRecipe.Title = model.Title;
            existingRecipe.Description = model.Description;
            existingRecipe.Ingredients = model.Ingredients;
            existingRecipe.Instructions = model.Instructions;
            existingRecipe.IsFree = model.IsFree;
            existingRecipe.IsApproved = model.IsApproved;

            _context.Update(existingRecipe);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRecipe(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Dashboard));
        }

        // ==========================================
        // 👥 USER MANAGEMENT
        // ==========================================

        public async Task<IActionResult> ManageUsers()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(await _context.Users.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> ToggleRole(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.Role = (user.Role == "Admin") ? "User" : "Admin";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageUsers));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageUsers));
        }
    }
}