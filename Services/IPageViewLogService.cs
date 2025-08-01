using PhoneStore.Models;

namespace PhoneStore.Services
{
    public interface IPageViewLogService
    {
        Task LogPageViewAsync(HttpContext httpContext, string pageTitle, int? pageLoadTime = null);
        Task<IEnumerable<PageViewLog>> GetRecentLogsAsync(int count = 100);
        Task<IEnumerable<PageViewLog>> GetLogsByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<Dictionary<string, int>> GetTopPagesAsync(int count = 10);
        Task<Dictionary<string, int>> GetTopBrowsersAsync(int count = 5);
        Task<Dictionary<string, int>> GetTopOperatingSystemsAsync(int count = 5);
        Task<Dictionary<string, int>> GetTopDevicesAsync(int count = 5);
        Task<int> GetTotalPageViewsAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<int> GetUniqueVisitorsAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<double> GetAverageTimeOnPageAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task CleanupOldLogsAsync(int daysToKeep = 90);
    }
} 