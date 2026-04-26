using System.ComponentModel.DataAnnotations;

namespace IceCreamParlour.Models
{
    public class NewRecipe
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Ingredients { get; set; } = string.Empty;

        [Required]
        public string Instructions { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        // jis user ne submit ki
        public int UserId { get; set; }
    }
}
