using IceCreamParlour.Models;

namespace IceCreamParlour.Models
{
    public class RegisterViewModel
    {
        public User User { get; set; } = new User();  // User properties
        public Payment Payment { get; set; } = new Payment();  // Payment properties
    }
}