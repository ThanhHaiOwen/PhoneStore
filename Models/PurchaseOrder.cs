using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStore.Models
{
    public class PurchaseOrder
    {
        public int Id { get; set; }
        [Required]
        public string OrderCode { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        [Required]
        public DateTime PurchaseDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, PartiallyReceived, Completed
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<PurchaseOrderItem> Items { get; set; } = new();
    }

    public class PurchaseOrderItem
    {
        public int Id { get; set; }
        [Required]
        public int PurchaseOrderId { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int QuantityOrdered { get; set; }
        public int QuantityReceived { get; set; } = 0;
        [Range(0, double.MaxValue)]
        public decimal UnitCost { get; set; }
        [NotMapped]
        public decimal Total => QuantityOrdered * UnitCost;
    }
} 