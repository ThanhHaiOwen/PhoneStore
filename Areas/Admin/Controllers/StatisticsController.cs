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
            var today = DateTime.Today;
            var fromDate = today.AddDays(-29);
            var fromMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-11);
            var fromYear = today.Year - 4;

            // Load core tables once (avoids EF Core SQLite decimal Sum/OrderBy limitations & speeds up dashboard)
            var allOrders = await _context.Orders.AsNoTracking().ToListAsync();
            var validOrders = allOrders.Where(o => o.Status != "Cancelled" && o.Status != "Hủy").ToList();

            var allOrderItems = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
            var validOrderItems = allOrderItems
                .Where(oi => oi.Order != null && oi.Product != null && oi.Order.Status != "Cancelled" && oi.Order.Status != "Hủy")
                .ToList();

            var allProducts = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();

            var ordersByDay = validOrders
                .Where(o => o.OrderDate >= fromDate)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(g => g.Date)
                .ToList();

            var ordersByMonth = validOrders
                .Where(o => o.OrderDate >= fromMonth)
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();

            var ordersByYear = validOrders
                .Where(o => o.OrderDate.Year >= fromYear)
                .GroupBy(o => o.OrderDate.Year)
                .Select(g => new { Year = g.Key, Count = g.Count() })
                .OrderBy(g => g.Year)
                .ToList();

            var bestSellingProducts = validOrderItems
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                .Select(g => new { ProductId = g.Key.ProductId, ProductName = g.Key.Name, TotalSold = g.Sum(x => x.Quantity) })
                .OrderByDescending(g => g.TotalSold)
                .Take(5)
                .ToList();

            var inventoryByProduct = allProducts
                .Select(p => new { ProductName = p.Name, StockQuantity = p.StockQuantity })
                .OrderBy(p => p.ProductName)
                .ToList();

            var importReceiptsCount = await _context.InventoryReceipts.CountAsync();
            var exportReceiptsCount = await _context.PurchaseOrders.CountAsync(po => po.Status == "Completed");

            var topCustomers = validOrders
                .GroupBy(o => new { o.UserId, o.CustomerName })
                .Select(g => new { UserId = g.Key.UserId, CustomerName = g.Key.CustomerName, OrderCount = g.Count(), TotalAmount = g.Sum(x => x.TotalAmount) })
                .OrderByDescending(g => g.OrderCount)
                .ThenByDescending(g => g.TotalAmount)
                .Take(5)
                .ToList();

            var totalOrders = allOrders.Count;
            var cancelledOrders = allOrders.Count(o => o.Status == "Cancelled" || o.Status == "Hủy");
            var activeOrders = totalOrders - cancelledOrders;

            var ordersByStatus = allOrders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();

            var deliveredOrders = allOrders.Count(o => o.Status == "Delivered");
            var completionRate = totalOrders > 0 ? (double)deliveredOrders / totalOrders * 100 : 0;

            var fromWeekStats = today.AddDays(-84);
            var ordersByWeek = allOrders
                .Where(o => o.OrderDate >= fromWeekStats)
                .GroupBy(o => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(o.OrderDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday))
                .Select(g => new { Week = g.Key, Count = g.Count() })
                .OrderBy(g => g.Week)
                .ToList();

            var cancelledOrdersWithReasons = allOrders
                .Where(o => (o.Status == "Cancelled" || o.Status == "Hủy") && !string.IsNullOrEmpty(o.Notes) && o.Notes.Contains("Lý do hủy:"))
                .ToList();

            var cancelReasons = cancelledOrdersWithReasons
                .Select(o => {
                    var noteParts = o.Notes!.Split("Lý do hủy:");
                    return noteParts.Length > 1 ? noteParts[1].Trim() : "Không xác định";
                })
                .GroupBy(reason => reason)
                .Select(g => new { Reason = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Cast<object>()
                .ToList();

            var bestSellingByQuantity = validOrderItems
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
                .ToList();

            var bestSellingByRevenue = validOrderItems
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
                .ToList();

            var lowStockProducts = allProducts
                .Where(p => p.StockQuantity <= 10)
                .Select(p => new {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    StockQuantity = p.StockQuantity,
                    Category = p.Category?.Name ?? "",
                    Brand = p.Brand
                })
                .OrderBy(p => p.StockQuantity)
                .ToList();

            var outOfStockProducts = allProducts
                .Where(p => p.StockQuantity == 0)
                .Select(p => new {
                    ProductName = p.Name,
                    Category = p.Category?.Name ?? "",
                    Brand = p.Brand
                })
                .ToList();

            var thirtyDaysAgo = today.AddDays(-30);
            var productsWithRecentSales = validOrderItems
                .Where(oi => oi.Order.OrderDate >= thirtyDaysAgo)
                .Select(oi => oi.ProductId)
                .Distinct()
                .ToHashSet();

            var productsWithoutSales = allProducts
                .Where(p => !productsWithRecentSales.Contains(p.Id))
                .Select(p => new {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    StockQuantity = p.StockQuantity,
                    Category = p.Category?.Name ?? "",
                    Brand = p.Brand,
                    Price = p.Price
                })
                .OrderBy(p => p.ProductName)
                .ToList();

            var totalViews = allProducts.Sum(p => p.ViewCount);
            var topViewedProducts = allProducts
                .OrderByDescending(p => p.ViewCount)
                .Take(10)
                .Select(p => new {
                    ProductName = p.Name,
                    ViewCount = p.ViewCount,
                    Category = p.Category?.Name ?? "",
                    Brand = p.Brand
                })
                .ToList();
            var averageViews = allProducts.Any() ? allProducts.Average(p => p.ViewCount) : 0;

            var totalProducts = allProducts.Count;
            var totalCategories = await _context.Categories.CountAsync();
            var totalBrands = allProducts.Select(p => p.Brand).Distinct().Count();
            var totalStockValue = allProducts.Sum(p => p.StockQuantity * p.Price);

            var stockValueByCategory = allProducts
                .Where(p => p.Category != null)
                .GroupBy(p => new { p.Category!.Id, p.Category.Name })
                .Select(g => new {
                    CategoryId = g.Key.Id,
                    CategoryName = g.Key.Name,
                    TotalValue = g.Sum(p => p.StockQuantity * p.Price),
                    TotalProducts = g.Count(),
                    TotalStock = g.Sum(p => p.StockQuantity)
                })
                .OrderByDescending(g => g.TotalValue)
                .ToList();

            var totalRevenue = validOrders.Sum(o => o.TotalAmount);

            var revenueByDay = validOrders
                .Where(o => o.OrderDate >= fromDate)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Date)
                .ToList();

            var revenueByMonth = validOrders
                .Where(o => o.OrderDate >= fromMonth)
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();

            var revenueByYear = validOrders
                .Where(o => o.OrderDate.Year >= fromYear)
                .GroupBy(o => o.OrderDate.Year)
                .Select(g => new { Year = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Year)
                .ToList();

            var revenueByProduct = bestSellingByRevenue;

            var revenueByCategory = validOrderItems
                .Where(oi => oi.Product.Category != null)
                .GroupBy(oi => new { oi.Product.Category!.Id, oi.Product.Category.Name })
                .Select(g => new {
                    CategoryId = g.Key.Id,
                    CategoryName = g.Key.Name,
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToList();

            var revenueByBrand = validOrderItems
                .Where(oi => oi.Product.Brand != null)
                .GroupBy(oi => oi.Product.Brand!)
                .Select(g => new {
                    Brand = g.Key,
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToList();

            var revenueByWeek = validOrders
                .Where(o => o.OrderDate >= fromWeekStats)
                .GroupBy(o => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(o.OrderDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday))
                .Select(g => new { Week = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(g => g.Week)
                .ToList();

            var averageOrderValue = validOrders.Any() ? validOrders.Average(o => o.TotalAmount) : 0;
            var averageDailyRevenue = revenueByDay.Any() ? revenueByDay.Average(r => r.Revenue) : 0;
            var averageMonthlyRevenue = revenueByMonth.Any() ? revenueByMonth.Average(r => r.Revenue) : 0;

            var currentMonth = today.Month;
            var currentYear = today.Year;
            var previousMonth = currentMonth == 1 ? 12 : currentMonth - 1;
            var previousYear = currentMonth == 1 ? currentYear - 1 : currentYear;

            var currentMonthRevenue = validOrders
                .Where(o => o.OrderDate.Month == currentMonth && o.OrderDate.Year == currentYear)
                .Sum(o => o.TotalAmount);

            var previousMonthRevenue = validOrders
                .Where(o => o.OrderDate.Month == previousMonth && o.OrderDate.Year == previousYear)
                .Sum(o => o.TotalAmount);

            var monthlyGrowthRate = previousMonthRevenue > 0
                ? ((currentMonthRevenue - previousMonthRevenue) / previousMonthRevenue) * 100
                : 0;

            var currentWeekStart = today.AddDays(-(int)today.DayOfWeek);
            var currentWeekRevenue = validOrders.Where(o => o.OrderDate >= currentWeekStart).Sum(o => o.TotalAmount);
            var previousWeekStart = currentWeekStart.AddDays(-7);
            var previousWeekRevenue = validOrders.Where(o => o.OrderDate >= previousWeekStart && o.OrderDate < currentWeekStart).Sum(o => o.TotalAmount);
            var weeklyGrowthRate = previousWeekRevenue > 0
                ? ((currentWeekRevenue - previousWeekRevenue) / previousWeekRevenue) * 100
                : 0;

            var revenueSummary = new
            {
                Today = validOrders.Where(o => o.OrderDate.Date == today.Date).Sum(o => o.TotalAmount),
                ThisWeek = currentWeekRevenue,
                ThisMonth = currentMonthRevenue,
                ThisYear = validOrders.Where(o => o.OrderDate.Year == currentYear).Sum(o => o.TotalAmount),
                PreviousWeek = previousWeekRevenue,
                PreviousMonth = previousMonthRevenue,
                PreviousYear = validOrders.Where(o => o.OrderDate.Year == previousYear).Sum(o => o.TotalAmount)
            };

            var allRevenueByBrand = validOrderItems
                .Where(oi => oi.Product.Brand != null)
                .GroupBy(oi => oi.Product.Brand!)
                .Select(g => new {
                    Brand = g.Key,
                    TotalSold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice),
                    AveragePrice = g.Average(x => x.UnitPrice),
                    OrderCount = g.Select(x => x.OrderId).Distinct().Count()
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToList();

            var allRevenueByCategory = validOrderItems
                .Where(oi => oi.Product.Category != null)
                .GroupBy(oi => new { oi.Product.Category!.Id, oi.Product.Category.Name })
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
                .ToList();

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
            ViewBag.OrdersByStatus = ordersByStatus;
            ViewBag.CompletionRate = completionRate;
            ViewBag.DeliveredOrders = deliveredOrders;
            ViewBag.OrdersByWeek = ordersByWeek;
            ViewBag.CancelReasons = cancelReasons;
            ViewBag.TotalViews = totalViews;
            ViewBag.TopViewedProducts = topViewedProducts;
            ViewBag.AverageViews = averageViews;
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

        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var purchaseOrder = new PurchaseOrder
            {
                OrderCode = $"PO-{DateTime.Now:yyyyMMddHHmmss}-{productId}",
                Supplier = "",
                PurchaseDate = DateTime.Now,
                TotalAmount = product.Price * 10,
                Status = "Pending",
                CreatedBy = User.Identity?.Name ?? "admin",
                CreatedAt = DateTime.Now,
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        ProductId = productId,
                        QuantityOrdered = 10,
                        UnitCost = product.Price
                    }
                }
            };
            _context.PurchaseOrders.Add(purchaseOrder);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã lập phiếu nhập hàng cho sản phẩm '{product.Name}'.";
            return RedirectToAction("Index");
        }
    }
}
