using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.Services;
using PhoneStore.ViewModels;
using X.PagedList;

namespace PhoneStore.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,WarehouseStaff")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailSender _emailSender;

    public AdminController(ApplicationDbContext context, IEmailSender emailSender)
    {
        _context = context;
        _emailSender = emailSender;
    }

    // GET: Admin
    public async Task<IActionResult> Index()
    {
        var allOrders = await _context.Orders
            .Include(o => o.OrderItems!)
                .ThenInclude(oi => oi.Product!)
                    .ThenInclude(p => p.Category)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        var allProducts = await _context.Products
            .Include(p => p.Category)
            .ToListAsync();

        var totalCategories = await _context.Categories.CountAsync();
        var allReviews = await _context.Reviews.ToListAsync();
        var totalCustomers = await _context.Users.CountAsync();

        var validOrders = allOrders
            .Where(o => o.Status != "Cancelled" && o.Status != "Hủy")
            .ToList();

        var today = DateTime.Today;
        var currentMonthStart = new DateTime(today.Year, today.Month, 1);
        var lastMonthStart = currentMonthStart.AddMonths(-1);

        var totalRevenue = validOrders.Sum(o => o.TotalAmount);
        var currentMonthRev = validOrders
            .Where(o => o.OrderDate >= currentMonthStart)
            .Sum(o => o.TotalAmount);
        var lastMonthRev = validOrders
            .Where(o => o.OrderDate >= lastMonthStart && o.OrderDate < currentMonthStart)
            .Sum(o => o.TotalAmount);

        double monthlyGrowth = 0;
        if (lastMonthRev > 0)
        {
            monthlyGrowth = (double)((currentMonthRev - lastMonthRev) / lastMonthRev * 100m);
        }
        else if (currentMonthRev > 0)
        {
            monthlyGrowth = 100;
        }

        // 30-day daily revenue & orders series
        var start30 = today.AddDays(-29);
        var dailyLabels = new List<string>();
        var dailyRevenue = new List<decimal>();
        var dailyOrderCounts = new List<int>();

        for (int i = 0; i < 30; i++)
        {
            var day = start30.AddDays(i);
            var dayOrders = validOrders.Where(o => o.OrderDate.Date == day).ToList();
            dailyLabels.Add(day.ToString("dd/MM"));
            dailyRevenue.Add(dayOrders.Sum(o => o.TotalAmount));
            dailyOrderCounts.Add(dayOrders.Count);
        }

        // Category sales breakdown
        var validItems = validOrders
            .Where(o => o.OrderItems != null)
            .SelectMany(o => o.OrderItems!)
            .Where(oi => oi.Product != null)
            .ToList();

        var totalItemRevenue = validItems.Sum(oi => oi.Quantity * oi.UnitPrice);

        var categorySales = validItems
            .GroupBy(oi => oi.Product!.Category?.Name ?? "Khác")
            .Select(g =>
            {
                var rev = g.Sum(x => x.Quantity * x.UnitPrice);
                return new CategorySalesItem
                {
                    CategoryName = g.Key,
                    Revenue = rev,
                    UnitsSold = g.Sum(x => x.Quantity),
                    SharePercent = totalItemRevenue > 0 ? (double)(rev / totalItemRevenue * 100m) : 0
                };
            })
            .OrderByDescending(c => c.Revenue)
            .ToList();

        // Top 6 selling products
        var topProducts = validItems
            .GroupBy(oi => new
            {
                oi.ProductId,
                Name = oi.Product!.Name,
                CategoryName = oi.Product!.Category?.Name ?? "",
                ImageUrl = oi.Product!.ImageUrl
            })
            .Select(g => new TopSellingProductItem
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                CategoryName = g.Key.CategoryName,
                ImageUrl = g.Key.ImageUrl,
                UnitsSold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.Quantity * x.UnitPrice)
            })
            .OrderByDescending(p => p.Revenue)
            .Take(6)
            .ToList();

        var lowStockList = allProducts
            .Where(p => p.StockQuantity <= 15)
            .OrderBy(p => p.StockQuantity)
            .Take(5)
            .ToList();

        var vm = new AdminDashboardViewModel
        {
            TotalRevenue = totalRevenue,
            CurrentMonthRevenue = currentMonthRev,
            LastMonthRevenue = lastMonthRev,
            MonthlyGrowthPercent = Math.Round(monthlyGrowth, 1),
            TotalOrders = allOrders.Count,
            ValidOrdersCount = validOrders.Count,
            PendingOrdersCount = allOrders.Count(o => o.Status == "Pending"),
            ProcessingOrdersCount = allOrders.Count(o => o.Status == "Processing"),
            ConfirmedOrdersCount = allOrders.Count(o => o.Status == "Confirmed"),
            DeliveredOrdersCount = allOrders.Count(o => o.Status == "Delivered"),
            CancelledOrdersCount = allOrders.Count(o => o.Status == "Cancelled" || o.Status == "Hủy"),
            AverageOrderValue = validOrders.Count > 0 ? totalRevenue / validOrders.Count : 0m,
            TotalProducts = allProducts.Count,
            TotalCategories = totalCategories,
            TotalStockUnits = allProducts.Sum(p => p.StockQuantity),
            LowStockCount = allProducts.Count(p => p.StockQuantity <= 15),
            TotalCustomers = totalCustomers,
            TotalReviews = allReviews.Count,
            AverageRating = allReviews.Any() ? Math.Round(allReviews.Average(r => r.Rating), 1) : 0,
            DailyLabels = dailyLabels,
            DailyRevenue = dailyRevenue,
            DailyOrderCounts = dailyOrderCounts,
            CategorySales = categorySales,
            TopProducts = topProducts,
            LowStockProducts = lowStockList,
            RecentOrders = allOrders.Take(8).ToList()
        };

        return View(vm);
    }

    // GET: Admin/Products
    public async Task<IActionResult> Products(int page = 1, int pageSize = 10)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToPagedListAsync(page, pageSize);
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalPages = products.PageCount;
        return View(products);
    }

    // GET: Admin/Products/Create
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProduct()
    {
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    // POST: Admin/Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProduct([Bind("Name,Description,Price,ImageUrl,Brand,Model,Color,Storage,RAM,Screen,Camera,Battery,Processor,StockQuantity,IsFeatured,CategoryId,SubcategoryId")] Product product, IFormFile? imageFile)
    {
        if (ModelState.IsValid)
        {
            // Xử lý upload ảnh an toàn (kiểm tra đuôi file, kích thước & magic bytes)
            if (imageFile != null && imageFile.Length > 0)
            {
                var imgCheck = PhoneStore.Helpers.FileUploadValidator.ValidateImage(imageFile);
                if (!imgCheck.IsValid)
                {
                    ModelState.AddModelError("ImageUrl", imgCheck.ErrorMessage ?? "Ảnh sản phẩm không hợp lệ.");
                    ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
                    var subList = await _context.Subcategories.Where(s => s.CategoryId == product.CategoryId).ToListAsync();
                    ViewData["SubcategoryId"] = new SelectList(subList, "Id", "Name", product.SubcategoryId);
                    return View(product);
                }

                var fileName = $"{Guid.NewGuid():N}{imgCheck.SafeExtension}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", fileName);

                var directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "/images/products/" + fileName;
            }
            
            _context.Add(product);
            await _context.SaveChangesAsync();
            await LogActivity("CreateProduct", "Product", product.Id, $"Admin thêm sản phẩm: {product.Name}");
            TempData["SuccessMessage"] = $"Đã thêm sản phẩm \"{product.Name}\" thành công.";
            return RedirectToAction(nameof(Products));
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        var subs = await _context.Subcategories.Where(s => s.CategoryId == product.CategoryId).ToListAsync();
        ViewData["SubcategoryId"] = new SelectList(subs, "Id", "Name", product.SubcategoryId);
        return View(product);
    }

    // GET: Admin/Products/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditProduct(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        
        // Load subcategories cho category hiện tại
        var subcategories = await _context.Subcategories
            .Where(s => s.CategoryId == product.CategoryId)
            .ToListAsync();
        ViewData["SubcategoryId"] = new SelectList(subcategories, "Id", "Name", product.SubcategoryId);
        
        return View(product);
    }

    // POST: Admin/Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditProduct(int id, [Bind("Id,Name,Description,Price,ImageUrl,Brand,Model,Color,Storage,RAM,Screen,Camera,Battery,Processor,StockQuantity,IsFeatured,CategoryId,SubcategoryId")] Product product, IFormFile? imageFile)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            try
            {
                // Xử lý upload ảnh mới an toàn (giữ nguyên ảnh cũ nếu không tải lên file mới)
                if (imageFile != null && imageFile.Length > 0)
                {
                    var imgCheck = PhoneStore.Helpers.FileUploadValidator.ValidateImage(imageFile);
                    if (!imgCheck.IsValid)
                    {
                        ModelState.AddModelError("ImageUrl", imgCheck.ErrorMessage ?? "Ảnh sản phẩm không hợp lệ.");
                        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
                        var subList = await _context.Subcategories.Where(s => s.CategoryId == product.CategoryId).ToListAsync();
                        ViewData["SubcategoryId"] = new SelectList(subList, "Id", "Name", product.SubcategoryId);
                        return View(product);
                    }

                    var fileName = $"{Guid.NewGuid():N}{imgCheck.SafeExtension}";
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", fileName);

                    var directory = Path.GetDirectoryName(filePath);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory!);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    existingProduct.ImageUrl = "/images/products/" + fileName;
                }
                else if (!string.IsNullOrWhiteSpace(product.ImageUrl))
                {
                    existingProduct.ImageUrl = product.ImageUrl;
                }

                // Chỉ cập nhật các trường chỉnh sửa, giữ nguyên ViewCount & CreatedAt
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Brand = product.Brand;
                existingProduct.Model = product.Model;
                existingProduct.Color = product.Color;
                existingProduct.Storage = product.Storage;
                existingProduct.RAM = product.RAM;
                existingProduct.Screen = product.Screen;
                existingProduct.Camera = product.Camera;
                existingProduct.Battery = product.Battery;
                existingProduct.Processor = product.Processor;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.IsFeatured = product.IsFeatured;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.SubcategoryId = product.SubcategoryId;
                existingProduct.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                await LogActivity("EditProduct", "Product", existingProduct.Id, $"Admin sửa sản phẩm: {existingProduct.Name}");
                TempData["SuccessMessage"] = $"Đã cập nhật sản phẩm \"{existingProduct.Name}\" (Giá: {existingProduct.Price:N0} ₫).";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Products));
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        
        // Load subcategories cho category hiện tại
        var subcategories = await _context.Subcategories
            .Where(s => s.CategoryId == product.CategoryId)
            .ToListAsync();
        ViewData["SubcategoryId"] = new SelectList(subcategories, "Id", "Name", product.SubcategoryId);
        
        return View(product);
    }

    // POST: Admin/Products/Delete/5 (Chỉ cho phép POST + AntiForgeryToken để chống CSRF)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.ProductId == product.Id);
        if (hasOrders)
        {
            TempData["ErrorMessage"] = $"Không thể xóa \"{product.Name}\" vì sản phẩm đã xuất hiện trong đơn hàng. Bạn nên đặt Tồn kho = 0 thay vì xóa.";
            return RedirectToAction(nameof(Products));
        }

        try
        {
            var relatedReviews = await _context.Reviews.Where(r => r.ProductId == product.Id).ToListAsync();
            if (relatedReviews.Any()) _context.Reviews.RemoveRange(relatedReviews);

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            await LogActivity("DeleteProduct", "Product", product.Id, $"Admin xóa sản phẩm: {product.Name}");
            TempData["SuccessMessage"] = $"Đã xóa sản phẩm \"{product.Name}\".";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = $"Không thể xóa \"{product.Name}\" do đang được liên kết với dữ liệu kho hoặc đơn hàng.";
        }

        return RedirectToAction(nameof(Products));
    }

    // GET: Admin/Orders
    public async Task<IActionResult> Orders()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    // POST: Admin/Orders/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order != null)
        {
            var oldStatus = order.Status;
            order.Status = status;
            
            if (status == "Confirmed")
            {
                // Trừ tồn kho sản phẩm
                foreach (var item in order.OrderItems)
                {
                    if (item.Product != null)
                    {
                        item.Product.StockQuantity -= item.Quantity;
                        if (item.Product.StockQuantity < 0) item.Product.StockQuantity = 0;
                    }
                }
                order.ShippedDate = DateTime.Now;
                // Gửi email thông báo đã xác nhận
                if (!string.IsNullOrEmpty(order.Email))
                {
                    try
                    {
                        var htmlMessage = GenerateOrderShippedEmail(order);
                        await _emailSender.SendEmailAsync(order.Email, "Đơn hàng đã được xác nhận - PhoneStore", htmlMessage);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to send confirmed email: {ex.Message}");
                    }
                }
            }
            // Thêm chức năng gửi email khi chuyển sang trạng thái 'Processing' hoặc 'Đang xử lý'
            else if (status == "Processing" || status == "Đang xử lý")
            {
                // Gửi email xác nhận đơn hàng cho khách hàng
                if (!string.IsNullOrEmpty(order.Email))
                {
                    try
                    {
                        var htmlMessage = GenerateOrderProcessingEmail(order);
                        await _emailSender.SendEmailAsync(order.Email, "Xác nhận đơn hàng - PhoneStore", htmlMessage);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to send processing email: {ex.Message}");
                    }
                }
            }
            else if (status == "Delivered")
            {
                order.DeliveredDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Orders));
    }

    // GET: Admin/Categories
    public async Task<IActionResult> Categories()
    {
        var categories = await _context.Categories
            .Include(c => c.Products)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    // GET: Admin/Categories/Create
    [Authorize(Roles = "Admin")]
    public IActionResult CreateCategory()
    {
        return View();
    }

    // POST: Admin/Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory([Bind("Name,Description,ImageUrl,IsActive")] Category category, IFormFile? imageFile)
    {
        if (ModelState.IsValid)
        {
            // Xử lý upload ảnh
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "categories", fileName);
                
                var directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }
                
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                
                category.ImageUrl = "/images/categories/" + fileName;
            }
            
            _context.Add(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        return View(category);
    }

    // GET: Admin/Categories/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditCategory(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: Admin/Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditCategory(int id, [Bind("Id,Name,Description,ImageUrl,IsActive")] Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(category);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(category.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Categories));
        }

        return View(category);
    }

    // GET: Admin/Categories/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: Admin/Categories/Delete/5
    [HttpPost, ActionName("DeleteCategory")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategoryConfirmed(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Categories));
    }
    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }

    private bool CategoryExists(int id)
    {
        return _context.Categories.Any(e => e.Id == id);
    }

    // GET: Admin/Roles
    public IActionResult Roles()
    {
        return RedirectToAction("Index", "Role", new { area = "" });
    }

    private string GenerateOrderProcessingEmail(Order order)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Đơn hàng đã được xác nhận</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f8f9fa; }}
        .order-details {{ background-color: white; padding: 20px; margin: 20px 0; border-radius: 5px; }}
        .item {{ border-bottom: 1px solid #eee; padding: 10px 0; }}
        .total {{ font-weight: bold; font-size: 18px; text-align: right; margin-top: 20px; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; }}
        .status {{ background-color: #28a745; color: white; padding: 5px 10px; border-radius: 3px; display: inline-block; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Đơn hàng đã được xác nhận!</h1>
            <p>Cảm ơn bạn đã đặt hàng tại PhoneStore</p>
        </div>
        
        <div class='content'>
            <div class='order-details'>
                <h2>Đơn hàng #{order.Id}</h2>
                <p><strong>Trạng thái:</strong> <span class='status'>Đã xác nhận</span></p>
                <p><strong>Ngày đặt:</strong> {order.OrderDate:dd/MM/yyyy HH:mm}</p>
                <p><strong>Khách hàng:</strong> {order.CustomerName}</p>
                <p><strong>Email:</strong> {order.Email}</p>
                <p><strong>Số điện thoại:</strong> {order.PhoneNumber}</p>
                <p><strong>Địa chỉ giao hàng:</strong> {order.ShippingAddress}</p>
                
                <h3>Chi tiết đơn hàng:</h3>";

        if (order.OrderItems != null)
        {
            foreach (var item in order.OrderItems)
            {
                html += $@"
                <div class='item'>
                    <p><strong>{item.Product?.Name}</strong></p>
                    <p>Số lượng: {item.Quantity} x ${item.UnitPrice:N2} = ${(item.Quantity * item.UnitPrice):N2}</p>
                </div>";
            }
        }

        html += $@"
                <div class='total'>
                    <p>Tổng tiền: ${order.TotalAmount:N2}</p>
                </div>
            </div>
            
            <div class='footer'>
                <p>Đơn hàng của bạn đã được xác nhận và đang được xử lý.</p>
                <p>Chúng tôi sẽ thông báo khi đơn hàng được giao.</p>
                <p>Cảm ơn bạn đã tin tưởng PhoneStore!</p>
            </div>
        </div>
    </div>
</body>
</html>";

        return html;
    }

    private string GenerateOrderShippedEmail(Order order)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Đơn hàng đã được giao</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f8f9fa; }}
        .order-details {{ background-color: white; padding: 20px; margin: 20px 0; border-radius: 5px; }}
        .item {{ border-bottom: 1px solid #eee; padding: 10px 0; }}
        .total {{ font-weight: bold; font-size: 18px; text-align: right; margin-top: 20px; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; }}
        .status {{ background-color: #007bff; color: white; padding: 5px 10px; border-radius: 3px; display: inline-block; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Đơn hàng đã được giao!</h1>
            <p>Đơn hàng của bạn đang trên đường đến</p>
        </div>
        
        <div class='content'>
            <div class='order-details'>
                <h2>Đơn hàng #{order.Id}</h2>
                <p><strong>Trạng thái:</strong> <span class='status'>Đã giao hàng</span></p>
                <p><strong>Ngày giao:</strong> {order.ShippedDate:dd/MM/yyyy HH:mm}</p>
                <p><strong>Khách hàng:</strong> {order.CustomerName}</p>
                <p><strong>Địa chỉ giao hàng:</strong> {order.ShippingAddress}</p>
                
                <h3>Chi tiết đơn hàng:</h3>";

        if (order.OrderItems != null)
        {
            foreach (var item in order.OrderItems)
            {
                html += $@"
                <div class='item'>
                    <p><strong>{item.Product?.Name}</strong></p>
                    <p>Số lượng: {item.Quantity} x ${item.UnitPrice:N2} = ${(item.Quantity * item.UnitPrice):N2}</p>
                </div>";
            }
        }

        html += $@"
                <div class='total'>
                    <p>Tổng tiền: ${order.TotalAmount:N2}</p>
                </div>
            </div>
            
            <div class='footer'>
                <p>Đơn hàng của bạn đã được giao và đang trên đường đến.</p>
                <p>Vui lòng chuẩn bị nhận hàng tại địa chỉ đã đăng ký.</p>
                <p>Cảm ơn bạn đã tin tưởng PhoneStore!</p>
            </div>
        </div>
    </div>
</body>
</html>";

        return html;
    }

    // GET: Admin/GetSubcategories
    [HttpGet]
    public async Task<IActionResult> GetSubcategories(int categoryId)
    {
        var subcategories = await _context.Subcategories
            .Where(s => s.CategoryId == categoryId)
            .Select(s => new { s.Id, s.Name })
            .ToListAsync();
        
        return Json(subcategories);
    }

    private async Task LogActivity(string action, string? entity, int? entityId, string? description)
    {
        var userId = User.Identity?.Name ?? "Unknown";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var log = new ActivityLog
        {
            UserId = userId,
            UserName = userId,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Description = description,
            Timestamp = DateTime.Now,
            IpAddress = ip
        };
        _context.ActivityLogs.Add(log);
        await _context.SaveChangesAsync();
    }
} 