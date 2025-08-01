using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class Category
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
        
        public ICollection<Product>? Products { get; set; }
        public ICollection<Subcategory>? Subcategories { get; set; }
    }
} 