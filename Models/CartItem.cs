using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
} 