using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using System.Text.RegularExpressions;

namespace PhoneStore.Services
{
    public class PageViewLogService : IPageViewLogService
    {
        private readonly ApplicationDbContext _context;

        public PageViewLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogPageViewAsync(HttpContext httpContext, string pageTitle, int? pageLoadTime = null)
        {
            try
            {
                var log = new PageViewLog
                {
                    PageUrl = httpContext.Request.Path + httpContext.Request.QueryString,
                    PageTitle = pageTitle,
                    UserAgent = httpContext.Request.Headers["User-Agent"].ToString(),
                    IpAddress = GetClientIpAddress(httpContext),
                    UserId = httpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                    UserName = httpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value,
                    SessionId = httpContext.Session?.Id,
                    Referrer = httpContext.Request.Headers["Referer"].ToString(),
                    ViewedAt = DateTime.Now,
                    PageLoadTime = pageLoadTime,
                    Language = httpContext.Request.Headers["Accept-Language"].ToString()
                };

                // Parse User Agent để lấy thông tin browser, OS, device
                ParseUserAgent(log);

                _context.PageViewLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log error nhưng không throw để không ảnh hưởng đến trải nghiệm người dùng
                Console.WriteLine($"Error logging page view: {ex.Message}");
            }
        }

        public async Task<IEnumerable<PageViewLog>> GetRecentLogsAsync(int count = 100)
        {
            return await _context.PageViewLogs
                .OrderByDescending(l => l.ViewedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<PageViewLog>> GetLogsByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _context.PageViewLogs
                .Where(l => l.ViewedAt >= fromDate && l.ViewedAt <= toDate)
                .OrderByDescending(l => l.ViewedAt)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetTopPagesAsync(int count = 10)
        {
            return await _context.PageViewLogs
                .GroupBy(l => l.PageUrl)
                .Select(g => new { PageUrl = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToDictionaryAsync(x => x.PageUrl, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetTopBrowsersAsync(int count = 5)
        {
            return await _context.PageViewLogs
                .Where(l => !string.IsNullOrEmpty(l.Browser))
                .GroupBy(l => l.Browser)
                .Select(g => new { Browser = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToDictionaryAsync(x => x.Browser, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetTopOperatingSystemsAsync(int count = 5)
        {
            return await _context.PageViewLogs
                .Where(l => !string.IsNullOrEmpty(l.OperatingSystem))
                .GroupBy(l => l.OperatingSystem)
                .Select(g => new { OS = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToDictionaryAsync(x => x.OS, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetTopDevicesAsync(int count = 5)
        {
            return await _context.PageViewLogs
                .Where(l => !string.IsNullOrEmpty(l.DeviceType))
                .GroupBy(l => l.DeviceType)
                .Select(g => new { Device = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToDictionaryAsync(x => x.Device, x => x.Count);
        }

        public async Task<int> GetTotalPageViewsAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.PageViewLogs.AsQueryable();
            
            if (fromDate.HasValue)
                query = query.Where(l => l.ViewedAt >= fromDate.Value);
            
            if (toDate.HasValue)
                query = query.Where(l => l.ViewedAt <= toDate.Value);

            return await query.CountAsync();
        }

        public async Task<int> GetUniqueVisitorsAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.PageViewLogs.AsQueryable();
            
            if (fromDate.HasValue)
                query = query.Where(l => l.ViewedAt >= fromDate.Value);
            
            if (toDate.HasValue)
                query = query.Where(l => l.ViewedAt <= toDate.Value);

            return await query.Select(l => l.IpAddress).Distinct().CountAsync();
        }

        public async Task<double> GetAverageTimeOnPageAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.PageViewLogs.AsQueryable();
            
            if (fromDate.HasValue)
                query = query.Where(l => l.ViewedAt >= fromDate.Value);
            
            if (toDate.HasValue)
                query = query.Where(l => l.ViewedAt <= toDate.Value);

            var avgTime = await query
                .Where(l => l.TimeOnPage.HasValue)
                .AverageAsync(l => l.TimeOnPage.Value);

            return avgTime;
        }

        public async Task CleanupOldLogsAsync(int daysToKeep = 90)
        {
            var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
            var oldLogs = await _context.PageViewLogs
                .Where(l => l.ViewedAt < cutoffDate)
                .ToListAsync();

            _context.PageViewLogs.RemoveRange(oldLogs);
            await _context.SaveChangesAsync();
        }

        private string GetClientIpAddress(HttpContext httpContext)
        {
            var ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (string.IsNullOrEmpty(ip))
                ip = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (string.IsNullOrEmpty(ip))
                ip = httpContext.Connection.RemoteIpAddress?.ToString();
            
            return ip ?? "Unknown";
        }

        private void ParseUserAgent(PageViewLog log)
        {
            if (string.IsNullOrEmpty(log.UserAgent))
                return;

            var userAgent = log.UserAgent.ToLower();

            // Parse Browser
            if (userAgent.Contains("chrome"))
                log.Browser = "Chrome";
            else if (userAgent.Contains("firefox"))
                log.Browser = "Firefox";
            else if (userAgent.Contains("safari") && !userAgent.Contains("chrome"))
                log.Browser = "Safari";
            else if (userAgent.Contains("edge"))
                log.Browser = "Edge";
            else if (userAgent.Contains("opera"))
                log.Browser = "Opera";
            else
                log.Browser = "Other";

            // Parse Operating System
            if (userAgent.Contains("windows"))
                log.OperatingSystem = "Windows";
            else if (userAgent.Contains("mac"))
                log.OperatingSystem = "macOS";
            else if (userAgent.Contains("linux"))
                log.OperatingSystem = "Linux";
            else if (userAgent.Contains("android"))
                log.OperatingSystem = "Android";
            else if (userAgent.Contains("ios"))
                log.OperatingSystem = "iOS";
            else
                log.OperatingSystem = "Other";

            // Parse Device Type
            if (userAgent.Contains("mobile"))
                log.DeviceType = "Mobile";
            else if (userAgent.Contains("tablet"))
                log.DeviceType = "Tablet";
            else
                log.DeviceType = "Desktop";
        }
    }
} 