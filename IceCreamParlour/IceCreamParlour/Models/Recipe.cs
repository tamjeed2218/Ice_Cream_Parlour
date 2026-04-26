using System.ComponentModel.DataAnnotations;

namespace IceCreamParlour.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public string PrepTime { get; set; } = "20-30 mins";

        public bool IsFree { get; set; }
        public bool IsFamous { get; set; } = false;

        public string ImagePath { get; set; } = string.Empty;

        // Approval logic
        public bool IsApproved { get; set; } = false;

        public int UserId { get; set; }
    }
}