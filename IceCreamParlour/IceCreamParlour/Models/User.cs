using System.ComponentModel.DataAnnotations;

namespace IceCreamParlour.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User";   // default

        [Required]  // Yeh add kiya (validation ke liye)
        public int PaymentAmount { get; set; }  // Changed to int for consistency

        public DateTime CreatedAt { get; set; } = DateTime.Now;  // Yeh add kiya (auto-set)
    }
}