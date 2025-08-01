using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [StringLength(500)]
        public string? ImageUrl { get; set; }
        
        [StringLength(500)]
        public string? Brand { get; set; }
        
        [StringLength(100)]
        public string? Model { get; set; }
        
        [StringLength(50)]
        public string? Color { get; set; }
        
        [StringLength(50)]
        public string? Storage { get; set; }
        
        [StringLength(50)]
        public string? RAM { get; set; }
        
        [StringLength(100)]
        public string? Screen { get; set; }
        
        [StringLength(100)]
        public string? Camera { get; set; }
        
        [StringLength(100)]
        public string? Battery { get; set; }
        
        [StringLength(100)]
        public string? Processor { get; set; }
        
        public int StockQuantity { get; set; }
        
        public bool IsFeatured { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string? Specifications { get; set; }
        
        [Display(Name = "Lượt xem")]
        public int ViewCount { get; set; } = 0;
        
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        
        public int? SubcategoryId { get; set; }
        public Subcategory? Subcategory { get; set; }
        
        public ICollection<CartItem>? CartItems { get; set; }
    }
} 