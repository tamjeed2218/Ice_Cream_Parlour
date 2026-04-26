using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using IceCreamParlour.Models;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace IceCreamParlour.Controllers
{
    public class RecipeController : Controller
    {
        private readonly IceCreamDbContext _context;

        public RecipeController(IceCreamDbContext context)
        {
            _context = context;
        }

        // 🔹 INDEX - Approved recipes ka main view
        public async Task<IActionResult> Index()
        {
            var approvedRecipes = await _context.Recipes
                .Where(r => r.IsApproved == true)
                .ToListAsync();
            return View(approvedRecipes);
        }

        // 🔥 FAMOUS RECIPES (Premium/Paid Logic)
        public async Task<IActionResult> FamousRecipies()
        {
            var famousRecipes = await _context.Recipes
                .Where(r => r.IsFree == false && r.IsApproved == true)
                .OrderByDescending(r => r.Id)
                .ToListAsync();
            return View(famousRecipes);
        }

        // 🔹 FREE RECIPES
        public async Task<IActionResult> FreeRecipes()
        {
            var freeRecipes = await _context.Recipes
                .Where(r => r.IsFree == true && r.IsApproved == true)
                .ToListAsync();
            return View(freeRecipes);
        }

        // 🔹 ADD RECIPE (GET)
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // 🔹 ADD RECIPE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Recipe recipe, IFormFile image)
        {
            if (image != null && image.Length > 0)
            {
                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/recipes");
                if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                recipe.ImagePath = "/images/recipes/" + fileName;
            }
            else
            {
                recipe.ImagePath = "/images/recipes/default-icecream.jpg";
            }

            recipe.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            recipe.IsApproved = false;

            if (string.IsNullOrEmpty(recipe.Title))
            {
                ModelState.AddModelError("Title", "Recipe Title is required!");
                return View(recipe);
            }

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Recipe submitted! Admin will review it soon.";
            return RedirectToAction("FreeRecipes");
        }

        // 🔹 DETAILS PAGE (FIXED: 404 Resolution) ✅
        public async Task<IActionResult> Details(int id)
        {
            var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            // Explicitly telling the controller to use "ViewRecipe.cshtml"
            return View("ViewRecipe", recipe);
        }

        // 🔹 ADMIN: MANAGE RECIPES
        public async Task<IActionResult> Manage()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Home");

            var recipes = await _context.Recipes.OrderByDescending(r => r.Id).ToListAsync();
            return View("ManageRecipe", recipes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Recipe updatedRecipe, IFormFile? ImageFile)
        {
            // 1. Admin Check
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Home");

            // 2. Database se purana record nikalein
            var existingRecipe = await _context.Recipes.FindAsync(updatedRecipe.Id);
            if (existingRecipe == null) return NotFound();

            try
            {
                // 3. Image Update Logic
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/recipes");
                    if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }
                    existingRecipe.ImagePath = "/images/recipes/" + fileName;
                }

                // 4. Manually updating fields (Yahan error skip ho jayega)
                existingRecipe.Title = updatedRecipe.Title;
                existingRecipe.IsFree = updatedRecipe.IsFree;
                existingRecipe.IsApproved = updatedRecipe.IsApproved;
                existingRecipe.Description = updatedRecipe.Description ?? ""; // Null handling
                existingRecipe.Ingredients = updatedRecipe.Ingredients ?? "";
                existingRecipe.Instructions = updatedRecipe.Instructions ?? "";

                // 5. Force Save
                _context.Recipes.Update(existingRecipe);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Flavor updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Kuch masla hua: " + ex.Message;
            }

            return RedirectToAction("Manage");
        }

        // 🔹 ADMIN: DELETE RECIPE
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Home");

            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Manage");
        }
    }
}