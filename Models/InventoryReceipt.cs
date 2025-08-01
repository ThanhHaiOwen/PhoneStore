using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStore.Models
{
    public class InventoryReceipt
    {
        public int Id { get; set; }
        [Required]
        public string ReceiptCode { get; set; } = string.Empty;
        [Required]
        public int PurchaseOrderId { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        [Required]
        public DateTime ReceiptDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public List<InventoryReceiptItem> Items { get; set; } = new();
        public List<InventoryAttachment> Attachments { get; set; } = new();
    }

    public class InventoryReceiptItem
    {
        public int Id { get; set; }
        [Required]
        public int InventoryReceiptId { get; set; }
        public InventoryReceipt? InventoryReceipt { get; set; }
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        [Range(0, double.MaxValue)]
        public decimal UnitCost { get; set; }
        [NotMapped]
        public decimal Total => Quantity * UnitCost;
    }

    public class InventoryAttachment
    {
        public int Id { get; set; }
        [Required]
        public int InventoryReceiptId { get; set; }
        public InventoryReceipt? InventoryReceipt { get; set; }
        [Required]
        public string FileName { get; set; } = string.Empty;
        [Required]
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
} 