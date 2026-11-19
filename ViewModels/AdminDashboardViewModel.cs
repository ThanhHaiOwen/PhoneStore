using PhoneStore.Models;

namespace PhoneStore.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Core KPIs
        public decimal TotalRevenue { get; set; }
        public decimal CurrentMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }
        public double MonthlyGrowthPercent { get; set; }

        public int TotalOrders { get; set; }
        public int ValidOrdersCount { get; set; }
        public int PendingOrdersCount { get; set; }
        public int ProcessingOrdersCount { get; set; }
        public int ConfirmedOrdersCount { get; set; }
        public int DeliveredOrdersCount { get; set; }
        public int CancelledOrdersCount { get; set; }

        public decimal AverageOrderValue { get; set; }

        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalStockUnits { get; set; }
        public int LowStockCount { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }

        // 30-Day Daily Series
        public List<string> DailyLabels { get; set; } = new();
        public List<decimal> DailyRevenue { get; set; } = new();
        public List<int> DailyOrderCounts { get; set; } = new();

        // Category Revenue Breakdown
        public List<CategorySalesItem> CategorySales { get; set; } = new();

        // Top Selling Products
        public List<TopSellingProductItem> TopProducts { get; set; } = new();

        // Low Stock Alerts
        public List<Product> LowStockProducts { get; set; } = new();

        // Recent Orders
        public List<Order> RecentOrders { get; set; } = new();
    }

    public class CategorySalesItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int UnitsSold { get; set; }
        public double SharePercent { get; set; }
    }

    public class TopSellingProductItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }
}
