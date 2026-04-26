using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IceCreamParlour.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        public int? UserId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [NotMapped]
        public string CustomerName { get => Name; set => Name = value; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact is required")]
        [StringLength(20)]
        public string Contact { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        [Required]
        [StringLength(20)]
        public string PaymentOption { get; set; } = string.Empty;

        public int DeliveryDays { get; set; } = 1;
        public string? Notes { get; set; }

        public string? RecipeTitle { get; set; }

        // ✅ Error Fix: Yeh line HTML ke error ko khatam karegi
        [NotMapped]
        public string? BookName { get => RecipeTitle; set => RecipeTitle = value; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Status { get; set; } = "Ordered";

        public string? CardNumber { get; set; }
        public string? Expiry { get; set; }
        public string? CVV { get; set; }
    }
}