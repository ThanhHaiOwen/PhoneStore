using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneStore.Areas.WarehouseStaff.Controllers
{
    [Area("WarehouseStaff")]
    [Authorize(Roles = "WarehouseStaff")]
    public class PurchaseOrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PurchaseOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hiển thị danh sách phiếu nhập hàng chờ xử lý
        public async Task<IActionResult> Index()
        {
            var pendingOrders = await _context.PurchaseOrders
                .Include(po => po.Items)
                .ThenInclude(i => i.Product)
                .Where(po => po.Status == "Pending")
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync();
            return View(pendingOrders);
        }

        // Hiển thị lịch sử phiếu nhập hàng đã hoàn thành
        public async Task<IActionResult> History()
        {
            var completedOrders = await _context.PurchaseOrders
                .Include(po => po.Items)
                .ThenInclude(i => i.Product)
                .Where(po => po.Status == "Completed")
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync();
            return View(completedOrders);
        }

        // Xem chi tiết phiếu nhập hàng
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(po => po.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        // Xác nhận nhập kho (lập phiếu xuất kho)
        [HttpPost]
        public async Task<IActionResult> ConfirmReceipt(int id)
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.Items)
                .FirstOrDefaultAsync(po => po.Id == id);
            if (order == null || order.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Phiếu nhập hàng không tồn tại hoặc đã được xử lý.";
                return RedirectToAction("Index");
            }

            // Lập phiếu xuất kho (InventoryReceipt)
            var receipt = new InventoryReceipt
            {
                ReceiptCode = $"IR-{System.DateTime.Now:yyyyMMddHHmmss}-{order.Id}",
                PurchaseOrderId = order.Id,
                ReceiptDate = System.DateTime.Now,
                TotalAmount = order.TotalAmount,
                CreatedBy = User.Identity?.Name ?? "warehouse",
                CreatedAt = System.DateTime.Now,
                Status = "Completed",
                Items = order.Items.Select(i => new InventoryReceiptItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.QuantityOrdered,
                    UnitCost = i.UnitCost
                }).ToList()
            };
            _context.InventoryReceipts.Add(receipt);

            // Cập nhật số lượng tồn kho cho từng sản phẩm
            foreach (var item in order.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.QuantityOrdered;
                }
            }

            // Cập nhật trạng thái phiếu nhập
            order.Status = "Completed";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã xác nhận nhập kho cho phiếu nhập hàng #{order.OrderCode}.";
            return RedirectToAction("Index");
        }
    }
} 