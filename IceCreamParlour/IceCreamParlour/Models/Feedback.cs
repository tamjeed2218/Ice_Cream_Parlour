using System.ComponentModel.DataAnnotations;

namespace IceCreamParlour.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Ye naya property admin control ke liye
        public bool IsApproved { get; set; } = false;
    }
}