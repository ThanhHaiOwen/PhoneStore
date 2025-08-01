using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStore.Services;
using PhoneStore.Models;

namespace PhoneStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PageViewLogController : Controller
    {
        private readonly IPageViewLogService _pageViewLogService;

        public PageViewLogController(IPageViewLogService pageViewLogService)
        {
            _pageViewLogService = pageViewLogService;
        }

        public async Task<IActionResult> Index()
        {
            var fromDate = DateTime.Today.AddDays(-30);
            var toDate = DateTime.Today;

            ViewBag.TotalPageViews = await _pageViewLogService.GetTotalPageViewsAsync(fromDate, toDate);
            ViewBag.UniqueVisitors = await _pageViewLogService.GetUniqueVisitorsAsync(fromDate, toDate);
            ViewBag.AverageTimeOnPage = await _pageViewLogService.GetAverageTimeOnPageAsync(fromDate, toDate);
            ViewBag.TopPages = await _pageViewLogService.GetTopPagesAsync(10);
            ViewBag.TopBrowsers = await _pageViewLogService.GetTopBrowsersAsync(5);
            ViewBag.TopOperatingSystems = await _pageViewLogService.GetTopOperatingSystemsAsync(5);
            ViewBag.TopDevices = await _pageViewLogService.GetTopDevicesAsync(5);

            return View();
        }

        public async Task<IActionResult> RecentLogs(int count = 100)
        {
            var logs = await _pageViewLogService.GetRecentLogsAsync(count);
            return View(logs);
        }

        public async Task<IActionResult> LogsByDate(DateTime? fromDate = null, DateTime? toDate = null)
        {
            fromDate ??= DateTime.Today.AddDays(-7);
            toDate ??= DateTime.Today;

            var logs = await _pageViewLogService.GetLogsByDateRangeAsync(fromDate.Value, toDate.Value);
            ViewBag.FromDate = fromDate.Value;
            ViewBag.ToDate = toDate.Value;

            return View(logs);
        }

        [HttpPost]
        public async Task<IActionResult> CleanupOldLogs(int daysToKeep = 90)
        {
            try
            {
                await _pageViewLogService.CleanupOldLogsAsync(daysToKeep);
                TempData["SuccessMessage"] = $"Đã xóa logs cũ hơn {daysToKeep} ngày thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xóa logs: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Analytics()
        {
            var today = DateTime.Today;
            var lastWeek = today.AddDays(-7);
            var lastMonth = today.AddDays(-30);

            ViewBag.TodayViews = await _pageViewLogService.GetTotalPageViewsAsync(today, today);
            ViewBag.LastWeekViews = await _pageViewLogService.GetTotalPageViewsAsync(lastWeek, today);
            ViewBag.LastMonthViews = await _pageViewLogService.GetTotalPageViewsAsync(lastMonth, today);

            ViewBag.TodayVisitors = await _pageViewLogService.GetUniqueVisitorsAsync(today, today);
            ViewBag.LastWeekVisitors = await _pageViewLogService.GetUniqueVisitorsAsync(lastWeek, today);
            ViewBag.LastMonthVisitors = await _pageViewLogService.GetUniqueVisitorsAsync(lastMonth, today);

            ViewBag.TopPages = await _pageViewLogService.GetTopPagesAsync(10);
            ViewBag.TopBrowsers = await _pageViewLogService.GetTopBrowsersAsync(5);
            ViewBag.TopOperatingSystems = await _pageViewLogService.GetTopOperatingSystemsAsync(5);
            ViewBag.TopDevices = await _pageViewLogService.GetTopDevicesAsync(5);

            return View();
        }
    }
} 