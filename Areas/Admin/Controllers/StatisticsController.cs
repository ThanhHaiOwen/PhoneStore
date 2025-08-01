using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStore.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using PhoneStore.Models;

namespace PhoneStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Thống kê số lượng đơn hàng theo ngày trong 30 ngày gần nhất (loại trừ đơn hàng đã hủy)
            var today = DateTime.Today;
            var fromDate = today.AddDays(-29);
            var ordersByDay = await _context.Orders
                .Where(o => o.OrderDate >= fromDate && o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(g => g.Date)
                .ToListAsync();

            // Thống kê số lượng đơn hàng theo tháng trong 12 tháng gần nhất (loại trừ đơn hàng đã hủy)
            var fromMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-11);
            var ordersByMonth = await _context.Orders
                .Where(o => o.OrderDate >= fromMonth && o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            // Thống kê số lượng đơn hàng theo năm (5 năm gần nhất) (loại trừ đơn hàng đã hủy)
            var fromYear = today.Year - 4;
            var ordersByYear = await _context.Orders
                .Where(o => o.OrderDate.Year >= fromYear && o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => o.OrderDate.Year)
                .Select(g => new { Year = g.Key, Count = g.Count() })
                .OrderBy(g => g.Year)
                .ToListAsync();

            // Thống kê top 5 sản phẩm bán chạy nhất (chỉ tính từ đơn hàng không bị hủy)
            var bestSellingProducts = await _context.OrderItems
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                .Select(g => new { ProductId = g.Key.ProductId, ProductName = g.Key.Name, TotalSold = g.Sum(x => x.Quantity) })
                .OrderByDescending(g => g.TotalSold)
                .Take(5)
                .ToListAsync();

            // Thống kê số lượng tồn kho từng sản phẩm
            var inventoryByProduct = await _context.Products
                .Select(p => new { ProductName = p.Name, StockQuantity = p.StockQuantity })
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            // Thống kê số lượng phiếu nhập kho và phiếu xuất kho
            var importReceiptsCount = await _context.InventoryReceipts.CountAsync();
            var exportReceiptsCount = await _context.PurchaseOrders.CountAsync(po => po.Status == "Completed");

            // Thống kê top 5 khách hàng mua nhiều nhất (chỉ tính từ đơn hàng không bị hủy)
            var topCustomers = await _context.Orders
                .Where(o => o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => new { o.UserId, o.CustomerName })
                .Select(g => new { UserId = g.Key.UserId, CustomerName = g.Key.CustomerName, OrderCount = g.Count(), TotalAmount = g.Sum(x => x.TotalAmount) })
                .OrderByDescending(g => g.OrderCount)
                .ThenByDescending(g => g.TotalAmount)
                .Take(5)
                .ToListAsync();

            // Thống kê tổng quan về trạng thái đơn hàng
            var totalOrders = await _context.Orders.CountAsync();
            var cancelledOrders = await _context.Orders.CountAsync(o => o.Status == "Cancelled" || o.Status == "Hủy");
            var activeOrders = totalOrders - cancelledOrders;

            // ========== THỐNG KÊ ĐƠN HÀNG CHI TIẾT ==========
            
            // 1. Số lượng đơn hàng theo trạng thái
            var ordersByStatus = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToListAsync();

            // 2. Tỷ lệ hoàn thành đơn hàng
            var deliveredOrders = await _context.Orders.CountAsync(o => o.Status == "Delivered");
            var completionRate = totalOrders > 0 ? (double)deliveredOrders / totalOrders * 100 : 0;

            // 3. Đơn hàng theo tuần trong 12 tuần gần nhất
            var fromWeekStats = today.AddDays(-84); // 12 tuần = 84 ngày
            var ordersForWeekStats = await _context.Orders
                .Where(o => o.OrderDate >= fromWeekStats)
                .ToListAsync();
            var ordersByWeek = ordersForWeekStats
                .GroupBy(o => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(o.OrderDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday))
                .Select(g => new { Week = g.Key, Count = g.Count() })
                .OrderBy(g => g.Week)
                .ToList();

            // 4. Phân tích lý do hủy đơn hàng
            var cancelledOrdersWithReasons = await _context.Orders
                .Where(o => (o.Status == "Cancelled" || o.Status == "Hủy") && !string.IsNullOrEmpty(o.Notes) && o.Notes.Contains("Lý do hủy:"))
                .ToListAsync();

            var cancelReasons = new List<object>();
            if (cancelledOrdersWithReasons.Any())
            {
                var reasonGroups = cancelledOrdersWithReasons
                    .Select(o => {
                        var noteParts = o.Notes.Split("Lý do hủy:");
                        return noteParts.Length > 1 ? noteParts[1].Trim() : "Không xác định";
                    })
                    .GroupBy(reason => reason)
                    .Select(g => new { Reason = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count)
                    .ToList();

                cancelReasons = reasonGroups.Cast<object>().ToList();
            }

            // ========== THỐNG KÊ SẢN PHẨM ==========
            
            // 1. Sản phẩm bán chạy nhất (theo số lượng và doanh thu)
            var bestSellingByQuantity = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name, oi.Product.Brand })
                .Select(g => new { 
                    ProductId = g.Key.ProductId, 
                    ProductName = g.Key.Name, 
                    Brand = g.Key.Brand,
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalSold)
                .Take(10)
                .ToListAsync();

            var bestSellingByRevenue = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name, oi.Product.Brand })
                .Select(g => new { 
                    ProductId = g.Key.ProductId, 
                    ProductName = g.Key.Name, 
                    Brand = g.Key.Brand,
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalRevenue)
                .Take(10)
                .ToListAsync();

            // 2. Sản phẩm tồn kho và cảnh báo hết hàng
            var lowStockProducts = await _context.Products
                .Where(p => p.StockQuantity <= 10) // Cảnh báo khi còn 10 sản phẩm trở xuống
                .Select(p => new { 
                    ProductId = p.Id, // Bổ sung dòng này
                    ProductName = p.Name, 
                    StockQuantity = p.StockQuantity,
                    Category = p.Category.Name,
                    Brand = p.Brand
                })
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            var outOfStockProducts = await _context.Products
                .Where(p => p.StockQuantity == 0)
                .Select(p => new { 
                    ProductName = p.Name, 
                    Category = p.Category.Name,
                    Brand = p.Brand
                })
                .ToListAsync();

            // 3. Sản phẩm không bán được (không có đơn hàng trong 30 ngày gần nhất)
            var thirtyDaysAgo = today.AddDays(-30);
            var productsWithRecentSales = await _context.OrderItems
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.OrderDate >= thirtyDaysAgo && oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .Select(oi => oi.ProductId)
                .Distinct()
                .ToListAsync();

            var productsWithoutSales = await _context.Products
                .Where(p => !productsWithRecentSales.Contains(p.Id))
                .Select(p => new { 
                    ProductId = p.Id, // Bổ sung dòng này
                    ProductName = p.Name, 
                    StockQuantity = p.StockQuantity,
                    Category = p.Category.Name,
                    Brand = p.Brand,
                    Price = p.Price
                })
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            // 4. Thống kê lượt xem sản phẩm
            var totalViews = await _context.Products.SumAsync(p => p.ViewCount);
            var topViewedProducts = await _context.Products
                .OrderByDescending(p => p.ViewCount)
                .Take(10)
                .Select(p => new { 
                    ProductName = p.Name, 
                    ViewCount = p.ViewCount,
                    Category = p.Category.Name,
                    Brand = p.Brand
                })
                .ToListAsync();
            var averageViews = await _context.Products.AnyAsync() ? await _context.Products.AverageAsync(p => p.ViewCount) : 0;

            // 5. Thống kê tổng quan sản phẩm
            var totalProducts = await _context.Products.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var totalBrands = await _context.Products.Select(p => p.Brand).Distinct().CountAsync();
            var totalStockValue = await _context.Products.SumAsync(p => p.StockQuantity * p.Price);

            // 6. Thống kê giá trị tồn kho theo danh mục
            var stockValueByCategory = await _context.Products
                .Include(p => p.Category)
                .GroupBy(p => new { p.Category.Id, p.Category.Name })
                .Select(g => new { 
                    CategoryId = g.Key.Id, 
                    CategoryName = g.Key.Name, 
                    TotalValue = g.Sum(p => p.StockQuantity * p.Price),
                    TotalProducts = g.Count(),
                    TotalStock = g.Sum(p => p.StockQuantity)
                })
                .OrderByDescending(g => g.TotalValue)
                .ToListAsync();

            // ========== THỐNG KÊ DOANH THU ==========
            
            // 1. Doanh thu tổng theo thời gian
            var totalRevenue = await _context.Orders
                .Where(o => o.Status != "Cancelled" && o.Status != "Hủy")
                .SumAsync(o => o.TotalAmount);

            // Doanh thu theo ngày trong 30 ngày gần nhất
            var revenueByDay = await _context.Orders
                .Where(o => o.OrderDate >= fromDate && o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Date)
                .ToListAsync();

            // Doanh thu theo tháng trong 12 tháng gần nhất
            var revenueByMonth = await _context.Orders
                .Where(o => o.OrderDate >= fromMonth && o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            // Doanh thu theo năm (5 năm gần nhất)
            var revenueByYear = await _context.Orders
                .Where(o => o.OrderDate.Year >= fromYear && o.Status != "Cancelled" && o.Status != "Hủy")
                .GroupBy(o => o.OrderDate.Year)
                .Select(g => new { Year = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Year)
                .ToListAsync();

            // 2. Doanh thu theo sản phẩm
            var revenueByProduct = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name, oi.Product.Brand })
                .Select(g => new { 
                    ProductId = g.Key.ProductId, 
                    ProductName = g.Key.Name, 
                    Brand = g.Key.Brand,
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalRevenue)
                .Take(10)
                .ToListAsync();

            // 3. Doanh thu theo danh mục
            var revenueByCategory = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .GroupBy(oi => new { oi.Product.Category.Id, oi.Product.Category.Name })
                .Select(g => new { 
                    CategoryId = g.Key.Id, 
                    CategoryName = g.Key.Name, 
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToListAsync();

            // 4. Doanh thu theo thương hiệu
            var revenueByBrand = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy" && oi.Product.Brand != null)
                .GroupBy(oi => oi.Product.Brand)
                .Select(g => new { 
                    Brand = g.Key, 
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToListAsync();

            // 5. Thống kê doanh thu theo tuần trong 12 tuần gần nhất
            var fromWeek = today.AddDays(-84); // 12 tuần = 84 ngày
            var ordersForWeek = await _context.Orders
                .Where(o => o.OrderDate >= fromWeek && o.Status != "Cancelled" && o.Status != "Hủy")
                .ToListAsync();
            var revenueByWeek = ordersForWeek
                .GroupBy(o => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(o.OrderDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday))
                .Select(g => new { Week = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Week)
                .ToList();

            // 6. Thống kê doanh thu trung bình
            var averageOrderValue = await _context.Orders
                .Where(o => o.Status != "Cancelled" && o.Status != "Hủy")
                .AnyAsync() ? await _context.Orders
                .Where(o => o.Status != "Cancelled" && o.Status != "Hủy")
                .AverageAsync(o => o.TotalAmount) : 0;

            var averageDailyRevenue = revenueByDay.Any() ? revenueByDay.Average(r => r.Revenue) : 0;
            var averageMonthlyRevenue = revenueByMonth.Any() ? revenueByMonth.Average(r => r.Revenue) : 0;

            // 7. Thống kê tăng trưởng doanh thu
            var currentMonth = today.Month;
            var currentYear = today.Year;
            var previousMonth = currentMonth == 1 ? 12 : currentMonth - 1;
            var previousYear = currentMonth == 1 ? currentYear - 1 : currentYear;

            // Doanh thu tháng hiện tại
            var currentMonthRevenue = await _context.Orders
                .Where(o => o.OrderDate.Month == currentMonth && o.OrderDate.Year == currentYear 
                           && o.Status != "Cancelled" && o.Status != "Hủy")
                .SumAsync(o => o.TotalAmount);

            // Doanh thu tháng trước
            var previousMonthRevenue = await _context.Orders
                .Where(o => o.OrderDate.Month == previousMonth && o.OrderDate.Year == previousYear 
                           && o.Status != "Cancelled" && o.Status != "Hủy")
                .SumAsync(o => o.TotalAmount);

            // Tính phần trăm tăng trưởng tháng
            var monthlyGrowthRate = previousMonthRevenue > 0 
                ? ((currentMonthRevenue - previousMonthRevenue) / previousMonthRevenue) * 100 
                : 0;

            // Doanh thu tuần hiện tại (tuần này)
            var currentWeekStart = today.AddDays(-(int)today.DayOfWeek);
            var currentWeekRevenue = await _context.Orders
                .Where(o => o.OrderDate >= currentWeekStart && o.Status != "Cancelled" && o.Status != "Hủy")
                .SumAsync(o => o.TotalAmount);

            // Doanh thu tuần trước
            var previousWeekStart = currentWeekStart.AddDays(-7);
            var previousWeekRevenue = await _context.Orders
                .Where(o => o.OrderDate >= previousWeekStart && o.OrderDate < currentWeekStart 
                           && o.Status != "Cancelled" && o.Status != "Hủy")
                .SumAsync(o => o.TotalAmount);

            // Tính phần trăm tăng trưởng tuần
            var weeklyGrowthRate = previousWeekRevenue > 0 
                ? ((currentWeekRevenue - previousWeekRevenue) / previousWeekRevenue) * 100 
                : 0;

            // 8. Thống kê doanh thu theo từng mốc thời gian (tổng hợp)
            var revenueSummary = new
            {
                Today = await _context.Orders
                    .Where(o => o.OrderDate.Date == today.Date && o.Status != "Cancelled" && o.Status != "Hủy")
                    .SumAsync(o => o.TotalAmount),
                ThisWeek = currentWeekRevenue,
                ThisMonth = currentMonthRevenue,
                ThisYear = await _context.Orders
                    .Where(o => o.OrderDate.Year == currentYear && o.Status != "Cancelled" && o.Status != "Hủy")
                    .SumAsync(o => o.TotalAmount),
                PreviousWeek = previousWeekRevenue,
                PreviousMonth = previousMonthRevenue,
                PreviousYear = await _context.Orders
                    .Where(o => o.OrderDate.Year == previousYear && o.Status != "Cancelled" && o.Status != "Hủy")
                    .SumAsync(o => o.TotalAmount)
            };

            // 9. Thống kê doanh thu theo thương hiệu chi tiết (tất cả, không chỉ top)
            var allRevenueByBrand = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy" && oi.Product.Brand != null)
                .GroupBy(oi => oi.Product.Brand)
                .Select(g => new { 
                    Brand = g.Key, 
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice),
                    AveragePrice = g.Average(x => x.UnitPrice),
                    OrderCount = g.Select(x => x.OrderId).Distinct().Count()
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToListAsync();

            // 10. Thống kê doanh thu theo danh mục chi tiết (tất cả, không chỉ top)
            var allRevenueByCategory = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .Where(oi => oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .GroupBy(oi => new { oi.Product.Category.Id, oi.Product.Category.Name })
                .Select(g => new { 
                    CategoryId = g.Key.Id, 
                    CategoryName = g.Key.Name, 
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice),
                    AveragePrice = g.Average(x => x.UnitPrice),
                    OrderCount = g.Select(x => x.OrderId).Distinct().Count(),
                    ProductCount = g.Select(x => x.ProductId).Distinct().Count()
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToListAsync();

            ViewBag.OrdersByDay = ordersByDay;
            ViewBag.OrdersByMonth = ordersByMonth;
            ViewBag.OrdersByYear = ordersByYear;
            ViewBag.BestSellingProducts = bestSellingProducts;
            ViewBag.InventoryByProduct = inventoryByProduct;
            ViewBag.ImportReceiptsCount = importReceiptsCount;
            ViewBag.ExportReceiptsCount = exportReceiptsCount;
            ViewBag.TopCustomers = topCustomers;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.CancelledOrders = cancelledOrders;
            ViewBag.ActiveOrders = activeOrders;

            // Thống kê đơn hàng chi tiết
            ViewBag.OrdersByStatus = ordersByStatus;
            ViewBag.CompletionRate = completionRate;
            ViewBag.DeliveredOrders = deliveredOrders;
            ViewBag.OrdersByWeek = ordersByWeek;
            ViewBag.CancelReasons = cancelReasons;

            ViewBag.TotalViews = totalViews;
            ViewBag.TopViewedProducts = topViewedProducts;
            ViewBag.AverageViews = averageViews;

            // Thống kê sản phẩm chi tiết
            ViewBag.BestSellingByQuantity = bestSellingByQuantity;
            ViewBag.BestSellingByRevenue = bestSellingByRevenue;
            ViewBag.LowStockProducts = lowStockProducts;
            ViewBag.OutOfStockProducts = outOfStockProducts;
            ViewBag.ProductsWithoutSales = productsWithoutSales;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalBrands = totalBrands;
            ViewBag.TotalStockValue = totalStockValue;
            ViewBag.StockValueByCategory = stockValueByCategory;

            // Thống kê doanh thu
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.RevenueByDay = revenueByDay;
            ViewBag.RevenueByMonth = revenueByMonth;
            ViewBag.RevenueByYear = revenueByYear;
            ViewBag.RevenueByProduct = revenueByProduct;
            ViewBag.RevenueByCategory = revenueByCategory;
            ViewBag.RevenueByBrand = revenueByBrand;
            ViewBag.RevenueByWeek = revenueByWeek;
            ViewBag.AverageOrderValue = averageOrderValue;
            ViewBag.AverageDailyRevenue = averageDailyRevenue;
            ViewBag.AverageMonthlyRevenue = averageMonthlyRevenue;
            
            // Thống kê tăng trưởng doanh thu
            ViewBag.CurrentMonthRevenue = currentMonthRevenue;
            ViewBag.PreviousMonthRevenue = previousMonthRevenue;
            ViewBag.MonthlyGrowthRate = monthlyGrowthRate;
            ViewBag.CurrentWeekRevenue = currentWeekRevenue;
            ViewBag.PreviousWeekRevenue = previousWeekRevenue;
            ViewBag.WeeklyGrowthRate = weeklyGrowthRate;
            ViewBag.RevenueSummary = revenueSummary;
            ViewBag.AllRevenueByBrand = allRevenueByBrand;
            ViewBag.AllRevenueByCategory = allRevenueByCategory;

            return View();
        }

        // Action lập phiếu nhập hàng cho sản phẩm sắp hết
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            // Tạo phiếu nhập hàng đơn giản (có thể mở rộng thành form chi tiết nếu muốn)
            var purchaseOrder = new PurchaseOrder
            {
                OrderCode = $"PO-{DateTime.Now:yyyyMMddHHmmss}-{productId}",
                Supplier = "",
                PurchaseDate = DateTime.Now,
                TotalAmount = product.Price * 10, // Mặc định nhập 10 sản phẩm, có thể sửa lại
                Status = "Pending",
                CreatedBy = User.Identity?.Name ?? "admin",
                CreatedAt = DateTime.Now,
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        ProductId = productId,
                        QuantityOrdered = 10, // Mặc định nhập 10 sản phẩm
                        UnitCost = product.Price
                    }
                }
            };
            _context.PurchaseOrders.Add(purchaseOrder);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã lập phiếu nhập hàng cho sản phẩm '{product.Name}'. <a href='/WarehouseStaff/PurchaseOrder/Index' target='_blank'>Xem danh sách phiếu nhập kho</a>";
            return RedirectToAction("Index");
        }
    }
} 