using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class InventoryReceiptCreateViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn đơn đặt hàng (PO)")]
        [Display(Name = "Đơn đặt hàng (PO)")]
        public int? PurchaseOrderId { get; set; }

        public IEnumerable<SelectListItem> PurchaseOrders { get; set; } = new List<SelectListItem>();

        // Danh sách sản phẩm thuộc PO
        public List<PurchaseOrderItemViewModel> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItemViewModel>();

        // Binding số lượng nhập kho
        public List<ReceivedItemViewModel> ReceivedItems { get; set; } = new List<ReceivedItemViewModel>();

        [Required(ErrorMessage = "Vui lòng đính kèm ít nhất 1 file")]
        public IFormFileCollection? Attachments { get; set; }

        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; }
    }

    public class PurchaseOrderItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int OrderedQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public int RemainingQuantity { get; set; }
    }

    public class ReceivedItemViewModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
} 