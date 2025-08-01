using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class Subcategory
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(200)]
        public string? ImageUrl { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Foreign key to Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        
        // Navigation property to Products
        public ICollection<Product>? Products { get; set; }
    }
} 