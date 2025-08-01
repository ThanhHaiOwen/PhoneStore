using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStore.Services;
using PhoneStore.ViewModels;
using PhoneStore.Models;
using System.Security.Claims;

namespace PhoneStore.Controllers
{
    [Authorize]
    public class LuckyWheelController : Controller
    {
        private readonly ILuckyWheelService _luckyWheelService;

        public LuckyWheelController(ILuckyWheelService luckyWheelService)
        {
            _luckyWheelService = luckyWheelService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var canSpin = await _luckyWheelService.CanUserSpinAsync(userId);
            var todaySpin = await _luckyWheelService.GetTodaySpinAsync(userId);
            var availablePrizes = await _luckyWheelService.GetAvailablePrizesAsync();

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
        public async Task<IActionResult> Spin()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập để quay may mắn" });
                }

                var spin = await _luckyWheelService.SpinAsync(userId);

                return Json(new 
                { 
                    success = true, 
                    message = spin.ResultMessage,
                    hasVoucher = spin.VoucherId.HasValue,
                    voucherId = spin.VoucherId
                });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra, vui lòng thử lại sau" });
            }
        }
    }
} 