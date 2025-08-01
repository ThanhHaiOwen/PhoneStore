using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Email { get; set; }
        
        public decimal TotalAmount { get; set; }
        
        public decimal ShippingFee { get; set; }
        
        public string Status { get; set; } = "Pending"; // Pending, Processing, Shipped, Delivered, Cancelled
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        public DateTime? ShippedDate { get; set; }
        
        public DateTime? DeliveredDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public string? VoucherCode { get; set; }
        public decimal? DiscountApplied { get; set; }
        
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
} 