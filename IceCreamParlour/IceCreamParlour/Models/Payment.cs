using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IceCreamParlour.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }  // Primary Key

        [Required]
        public int UserId { get; set; }  // Foreign Key to User

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }  // Navigation Property, nullable

        [Required]
        public int PaymentAmount { get; set; }  // e.g., 15 or 150

        [Required]
        public string? CardNumber { get; set; }  // Card number, nullable

        [Required]
        public string? ExpiryDate { get; set; }  // e.g., "12/25", nullable

        [Required]
        public string? CVV { get; set; }  // CVV, nullable

        [Required]
        public string? CardholderName { get; set; }  // Cardholder name, nullable

        public DateTime PaymentDate { get; set; } = DateTime.Now;  // Auto-set on creation
    }
}