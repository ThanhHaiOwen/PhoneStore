using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;

namespace PhoneStore.Services;

public class InventoryService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    public InventoryService(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<(bool Success, string Message)> CreateInventoryReceiptAsync(
        InventoryReceipt receipt,
        List<InventoryReceiptItem> items,
        List<IFormFile> attachments)
    {
        // Kiểm tra PO tồn tại
        var po = await _context.PurchaseOrders
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == receipt.PurchaseOrderId);
        if (po == null)
            return (false, "Không tìm thấy phiếu đặt hàng (PO)");

        // Kiểm tra ngày nhập
        if (receipt.ReceiptDate < po.PurchaseDate || receipt.ReceiptDate > DateTime.Now)
            return (false, "Ngày nhập không hợp lệ");

        // Kiểm tra từng sản phẩm
        foreach (var item in items)
        {
            var poItem = po.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (poItem == null)
                return (false, $"Sản phẩm ID {item.ProductId} không thuộc PO");
            int remaining = poItem.QuantityOrdered - poItem.QuantityReceived;
            if (item.Quantity < 1 || item.Quantity > remaining)
                return (false, $"Số lượng nhập cho sản phẩm {item.ProductId} không hợp lệ");
            if (item.UnitCost < 0)
                return (false, $"Đơn giá nhập cho sản phẩm {item.ProductId} không hợp lệ");
        }

        // Kiểm tra file chứng từ
        if (attachments == null || attachments.Count == 0)
            return (false, "Phải upload ít nhất 1 chứng từ");
        foreach (var file in attachments)
        {
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (ext != ".pdf" && ext != ".jpg" && ext != ".jpeg")
                return (false, "Chỉ chấp nhận file PDF, JPG");
            if (file.Length > 5 * 1024 * 1024)
                return (false, "Dung lượng file tối đa 5MB");
        }

        // Lưu phiếu nhập
        receipt.CreatedAt = DateTime.Now;
        receipt.TotalAmount = items.Sum(i => i.Quantity * i.UnitCost);
        receipt.Items = items;
        _context.InventoryReceipts.Add(receipt);

        // Cập nhật PO và tồn kho
        foreach (var item in items)
        {
            var poItem = po.Items.First(i => i.ProductId == item.ProductId);
            poItem.QuantityReceived += item.Quantity;
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
                product.StockQuantity += item.Quantity;
        }
        // Nếu tất cả sản phẩm đã nhận đủ thì PO hoàn thành
        if (po.Items.All(i => i.QuantityReceived >= i.QuantityOrdered))
            po.Status = "Completed";
        else
            po.Status = "PartiallyReceived";

        // Lưu file chứng từ
        var uploadDir = Path.Combine(_env.WebRootPath, "inventory-attachments");
        if (!Directory.Exists(uploadDir))
            Directory.CreateDirectory(uploadDir);
        receipt.Attachments = new List<InventoryAttachment>();
        foreach (var file in attachments)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            receipt.Attachments.Add(new InventoryAttachment
            {
                FileName = file.FileName,
                FilePath = $"/inventory-attachments/{fileName}",
                UploadedAt = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();
        return (true, "Nhập kho thành công");
    }
} 