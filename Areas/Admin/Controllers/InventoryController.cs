using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.Services;

namespace PhoneStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,WarehouseStaff")]
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly InventoryService _inventoryService;
        public InventoryController(ApplicationDbContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        // GET: Admin/Inventory
        public async Task<IActionResult> Index()
        {
            var receipts = await _context.InventoryReceipts
                .Include(r => r.PurchaseOrder)
                .OrderByDescending(r => r.ReceiptDate)
                .ToListAsync();
            return View(receipts);
        }

        // GET: Admin/Inventory/Create
        public async Task<IActionResult> Create()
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

        // POST: Admin/Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InventoryReceipt receipt, List<InventoryReceiptItem> items, List<IFormFile> attachments)
        {
            if (!ModelState.IsValid)
            {
                // Chỉ PO chưa hoàn thành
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
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Inventory/Details/5
        public async Task<IActionResult> Details(int? id)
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

        // GET: Admin/Inventory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var receipt = await _context.InventoryReceipts
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (receipt == null) return NotFound();
            
            ViewBag.Products = await _context.Products.ToListAsync();
            return View(receipt);
        }

        // POST: Admin/Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InventoryReceipt receipt)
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
                return RedirectToAction(nameof(History));
            }
            ViewBag.Products = await _context.Products.ToListAsync();
            return View(receipt);
        }

        // POST: Admin/Inventory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Chỉ Admin mới được xóa
        public async Task<IActionResult> Delete(int id)
        {
            var receipt = await _context.InventoryReceipts.FindAsync(id);
            if (receipt != null)
            {
                _context.InventoryReceipts.Remove(receipt);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(History));
        }

        // GET: Admin/Inventory/History
        public async Task<IActionResult> History()
        {
            var receipts = await _context.InventoryReceipts
                .Include(r => r.Items).ThenInclude(i => i.Product)
                .OrderByDescending(r => r.ReceiptDate)
                .ToListAsync();
            return View(receipts);
        }

        // GET: Admin/Inventory/DownloadAttachment/5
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

        private bool InventoryReceiptExists(int id)
        {
            return _context.InventoryReceipts.Any(e => e.Id == id);
        }
    }
} 