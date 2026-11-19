using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStore.Models;
using PhoneStore.Services;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PhoneStore.Controllers
{
    [Authorize]
    public class VouchersController : Controller
    {
        private readonly IVoucherService _voucherService;
        public VouchersController(IVoucherService voucherService) => _voucherService = voucherService;

        public async Task<IActionResult> MyVouchers()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userVouchers = (await _voucherService.GetUserVouchersAsync(userId)).ToList();
            var all = (await _voucherService.ListAsync(new FilterDto { IsActive = true })).ToList();
            var unclaimed = all.Where(v => !userVouchers.Any(uv => uv.VoucherId == v.Id)).ToList();
            ViewBag.UnclaimedVouchers = unclaimed;
            return View(userVouchers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Claim(string code)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                await _voucherService.ClaimAsync(userId, code);
                TempData["Message"] = "Voucher claimed!";
            }
            catch (System.Exception ex)
            {
                TempData["Message"] = ex.Message;
            }
            return RedirectToAction(nameof(MyVouchers));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TestVouchers(decimal? cartTotal = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var allVouchers = await _voucherService.GetUserVouchersAsync(userId);
            
            // Sử dụng cart total được truyền vào hoặc mặc định 1 triệu
            var testCartTotal = cartTotal ?? 1000000m;
            var usableVouchers = await _voucherService.GetUserUsableVouchersAsync(userId, testCartTotal);
            var debugInfo = await _voucherService.GetUserVoucherDebugInfoAsync(userId, testCartTotal);
            
            // Log chi tiết để debug
            Console.WriteLine($"[TestVouchers] User ID: {userId}");
            Console.WriteLine($"[TestVouchers] Cart Total: {testCartTotal:N0}₫");
            Console.WriteLine($"[TestVouchers] Total vouchers: {allVouchers.Count()}");
            Console.WriteLine($"[TestVouchers] Usable vouchers: {usableVouchers.Count()}");
            
            foreach (var info in debugInfo)
            {
                Console.WriteLine($"[TestVouchers] Voucher {info.Voucher.Code}:");
                Console.WriteLine($"  - Active: {info.IsActive}");
                Console.WriteLine($"  - Date Range: {info.IsInDateRange} (Start: {info.Voucher.StartDate:yyyy-MM-dd}, End: {info.Voucher.EndDate:yyyy-MM-dd})");
                Console.WriteLine($"  - Global Limit: {info.IsUnderGlobalLimit} (Used: {info.Voucher.UsedCount}/{info.Voucher.GlobalUsageLimit})");
                Console.WriteLine($"  - User Limit: {info.IsUnderUserLimit} (Redeemed: {info.UserVoucher.RedeemedCount}/{info.Voucher.PerUserUsageLimit})");
                Console.WriteLine($"  - Min Total: {info.MeetsMinTotal} (Cart: {testCartTotal:N0}₫, Required: {info.Voucher.MinOrderTotal:N0}₫)");
                Console.WriteLine($"  - Usable: {info.IsUsable}");
            }
            
            ViewBag.AllVouchers = allVouchers;
            ViewBag.UsableVouchers = usableVouchers;
            ViewBag.DebugInfo = debugInfo;
            ViewBag.CartTotal = testCartTotal;
            ViewBag.UserId = userId;
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTestVoucher()
        {
            try
            {
                var testVoucher = new VoucherCreateDto
                {
                    Code = "TEST100K",
                    Type = VoucherType.FixedAmount,
                    DiscountValue = 100000m, // 100k VND
                    MinOrderTotal = 1000000m, // 1 triệu VND
                    StartDate = DateTime.UtcNow.AddDays(-1),
                    EndDate = DateTime.UtcNow.AddDays(30),
                    GlobalUsageLimit = 100,
                    PerUserUsageLimit = 1
                };
                
                await _voucherService.CreateAsync(testVoucher);
                TempData["Message"] = "Test voucher created successfully!";
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error creating test voucher: {ex.Message}";
            }
            
            return RedirectToAction(nameof(TestVouchers));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ClaimAllVouchers()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var allVouchers = await _voucherService.ListAsync(new FilterDto { IsActive = true });
            var userVouchers = await _voucherService.GetUserVouchersAsync(userId);
            
            int claimedCount = 0;
            foreach (var voucher in allVouchers)
            {
                if (!userVouchers.Any(uv => uv.VoucherId == voucher.Id))
                {
                    try
                    {
                        await _voucherService.ClaimAsync(userId, voucher.Code);
                        claimedCount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to claim voucher {voucher.Code}: {ex.Message}");
                    }
                }
            }
            
            TempData["Message"] = $"Successfully claimed {claimedCount} vouchers!";
            return RedirectToAction(nameof(TestVouchers));
        }
    }
} 