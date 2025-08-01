using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.Services;

namespace PhoneStore.Areas.WarehouseStaff.Controllers
{
    [Area("WarehouseStaff")]
    [Authorize(Roles = "WarehouseStaff")]
    public class WarehouseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly InventoryService _inventoryService;

        public WarehouseController(ApplicationDbContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        // GET: WarehouseStaff Dashboard
        public async Task<IActionResult> Index()
        {
            // Thống kê cho nhân viên kho
            var totalProducts = await _context.Products.CountAsync();
            var totalInventoryReceipts = await _context.InventoryReceipts.CountAsync();
            var recentReceipts = await _context.InventoryReceipts
                .Include(r => r.Items)
                .OrderByDescending(r => r.ReceiptDate)
                .Take(5)
                .ToListAsync();

            // Tính tổng giá trị kho
            var totalInventoryValue = await _context.Products
                .SumAsync(p => p.Price * p.StockQuantity);

            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalInventoryReceipts = totalInventoryReceipts;
            ViewBag.TotalInventoryValue = totalInventoryValue;
            ViewBag.RecentReceipts = recentReceipts;

            return View();
        }

        // GET: WarehouseStaff/Products - Xem danh sách sản phẩm
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(products);
        }

        // GET: WarehouseStaff/Products/Details/5 - Xem chi tiết sản phẩm
        public async Task<IActionResult> ProductDetails(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Subcategory)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // GET: WarehouseStaff/Inventory - Quản lý kho
        public async Task<IActionResult> Inventory()
        {
            var receipts = await _context.InventoryReceipts
                .Include(r => r.PurchaseOrder)
                .OrderByDescending(r => r.ReceiptDate)
                .ToListAsync();

            return View(receipts);
        }

        // GET: WarehouseStaff/Inventory/Create - Tạo phiếu nhập kho
        public async Task<IActionResult> CreateReceipt()
        {
            // Chỉ PO chưa hoàn thành
            var pos = await _context.PurchaseOrders
                .Where(po => po.Status != "Completed")
                .Include(po => po.Items)
                .ToListAsync();

            var viewModel = new InventoryReceiptCreateViewModel
            {
                PurchaseOrders = pos.Select(po => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = po.Id.ToString(),
                    Text = $"PO#{po.Id} - {po.Supplier}"
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: WarehouseStaff/Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReceipt(InventoryReceipt receipt, List<InventoryReceiptItem> items, List<IFormFile> attachments)
        {
            if (!ModelState.IsValid)
            {
                var pos = await _context.PurchaseOrders
                    .Where(po => po.Status != "Completed")
                    .Include(po => po.Items)
                    .ToListAsync();
                ViewBag.PurchaseOrders = pos;
                return View(receipt);
            }

            var result = await _inventoryService.CreateInventoryReceiptAsync(receipt, items, attachments);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                var pos = await _context.PurchaseOrders
                    .Where(po => po.Status != "Completed")
                    .Include(po => po.Items)
                    .ToListAsync();
                ViewBag.PurchaseOrders = pos;
                return View(receipt);
            }

            return RedirectToAction(nameof(Inventory));
        }

        // GET: WarehouseStaff/Inventory/Details/5
        public async Task<IActionResult> ReceiptDetails(int? id)
        {
            if (id == null) return NotFound();

            var receipt = await _context.InventoryReceipts
                .Include(r => r.PurchaseOrder)
                .Include(r => r.Items).ThenInclude(i => i.Product)
                .Include(r => r.Attachments)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (receipt == null) return NotFound();

            return View(receipt);
        }

        // GET: WarehouseStaff/Inventory/Edit/5
        public async Task<IActionResult> EditReceipt(int? id)
        {
            if (id == null) return NotFound();

            var receipt = await _context.InventoryReceipts
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (receipt == null) return NotFound();

            ViewBag.Products = await _context.Products.ToListAsync();
            return View(receipt);
        }

        // POST: WarehouseStaff/Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditReceipt(int id, InventoryReceipt receipt)
        {
            if (id != receipt.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(receipt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventoryReceiptExists(receipt.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Inventory));
            }

            ViewBag.Products = await _context.Products.ToListAsync();
            return View(receipt);
        }

        // GET: WarehouseStaff/Inventory/History
        public async Task<IActionResult> ReceiptHistory()
        {
            var receipts = await _context.InventoryReceipts
                .Include(r => r.Items).ThenInclude(i => i.Product)
                .OrderByDescending(r => r.ReceiptDate)
                .ToListAsync();

            return View(receipts);
        }

        // GET: WarehouseStaff/Inventory/DownloadAttachment/5
        public async Task<IActionResult> DownloadAttachment(int id)
        {
            var attachment = await _context.InventoryAttachments.FindAsync(id);
            if (attachment == null) return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));
            var ext = Path.GetExtension(filePath).ToLower();
            var contentType = ext == ".pdf" ? "application/pdf" : "image/jpeg";
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(fileBytes, contentType, attachment.FileName);
        }

        // GET: WarehouseStaff/Reports - Báo cáo kho
        public async Task<IActionResult> Reports()
        {
            // Thống kê tổng quan kho
            var totalProducts = await _context.Products.CountAsync();
            var lowStockProducts = await _context.Products
                .Where(p => p.StockQuantity <= 10)
                .CountAsync();
            var outOfStockProducts = await _context.Products
                .Where(p => p.StockQuantity == 0)
                .CountAsync();

            // Top sản phẩm có tồn kho cao nhất
            var topStockProducts = await _context.Products
                .OrderByDescending(p => p.StockQuantity)
                .Take(10)
                .ToListAsync();

            // Top sản phẩm có tồn kho thấp nhất
            var lowStockProductsList = await _context.Products
                .Where(p => p.StockQuantity <= 10)
                .OrderBy(p => p.StockQuantity)
                .Take(10)
                .ToListAsync();

            ViewBag.TotalProducts = totalProducts;
            ViewBag.LowStockProducts = lowStockProducts;
            ViewBag.OutOfStockProducts = outOfStockProducts;
            ViewBag.TopStockProducts = topStockProducts;
            ViewBag.LowStockProductsList = lowStockProductsList;

            return View();
        }

        private bool InventoryReceiptExists(int id)
        {
            return _context.InventoryReceipts.Any(e => e.Id == id);
        }
    }
} 