using Microsoft.EntityFrameworkCore;

namespace IceCreamParlour.Models
{
    public class IceCreamDbContext : DbContext
    {
        public IceCreamDbContext(DbContextOptions<IceCreamDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Recipe> Recipes { get; set; }

        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<NewRecipe> NewRecipes { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}
