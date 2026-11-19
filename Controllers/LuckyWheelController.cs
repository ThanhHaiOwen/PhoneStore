using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhoneStore.Services;
using PhoneStore.ViewModels;
using PhoneStore.Models;
using System.Security.Claims;

namespace PhoneStore.Controllers
{
    public class LuckyWheelController : Controller
    {
        private readonly ILuckyWheelService _luckyWheelService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public LuckyWheelController(
            ILuckyWheelService luckyWheelService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _luckyWheelService = luckyWheelService;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var availablePrizes = await _luckyWheelService.GetAvailablePrizesAsync();

            bool canSpin = false;
            LuckyWheelSpin? todaySpin = null;
            bool isValidUser = false;

            if (!string.IsNullOrEmpty(userId))
            {
                var dbUser = await _userManager.FindByIdAsync(userId);
                if (dbUser == null)
                {
                    // Cookie cũ từ DB trước không còn user -> đăng xuất tự động để tránh lỗi FK
                    await _signInManager.SignOutAsync();
                    ViewBag.SessionExpired = true;
                }
                else
                {
                    isValidUser = true;
                    canSpin = await _luckyWheelService.CanUserSpinAsync(userId);
                    todaySpin = await _luckyWheelService.GetTodaySpinAsync(userId);
                }
            }

            ViewBag.IsValidAuthenticated = isValidUser;

            var viewModel = new LuckyWheelViewModel
            {
                CanSpin = canSpin,
                TodaySpin = todaySpin,
                AvailablePrizes = availablePrizes,
                PrizeCount = availablePrizes.Count
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Spin()
        {
            try
            {
                if (User.Identity?.IsAuthenticated != true)
                {
                    return Json(new { success = false, requireLogin = true, message = "Vui lòng đăng nhập để quay may mắn." });
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    await _signInManager.SignOutAsync();
                    return Json(new { success = false, requireLogin = true, message = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại." });
                }

                var dbUser = await _userManager.FindByIdAsync(userId);
                if (dbUser == null)
                {
                    await _signInManager.SignOutAsync();
                    return Json(new { success = false, requireLogin = true, message = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại để tiếp tục quay thưởng." });
                }

                var spin = await _luckyWheelService.SpinAsync(userId);
                var voucher = spin.Voucher;
                string discountText = voucher != null
                    ? (voucher.Type == VoucherType.Percent ? $"{voucher.DiscountValue:0.##}%" : $"{voucher.DiscountValue:N0}₫")
                    : "";

                return Json(new
                {
                    success = true,
                    message = spin.ResultMessage,
                    hasVoucher = spin.VoucherId.HasValue,
                    voucherId = spin.VoucherId,
                    voucherCode = voucher?.Code ?? "",
                    discountText
                });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LuckyWheel.Spin] Error: {ex}");
                return Json(new { success = false, message = "Không thể thực hiện lượt quay lúc này. Vui lòng tải lại trang và thử lại." });
            }
        }
    }
}
