using Microsoft.AspNetCore.Mvc;
using PhoneStore.Models;
using PhoneStore.Services;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Http;
using X.PagedList;

namespace PhoneStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VouchersController : Controller
    {
        private readonly IVoucherService _voucherService;
        public VouchersController(IVoucherService voucherService) => _voucherService = voucherService;

        public async Task<IActionResult> Index(bool? isActive, string search, int page = 1, int pageSize = 10)
        {
            var filter = new FilterDto { IsActive = isActive, Search = search };
            var vouchers = await _voucherService.ListAsync(filter);
            var pagedVouchers = vouchers.ToPagedList(page, pageSize);
            ViewBag.IsActive = isActive;
            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = pagedVouchers.PageCount;
            return View(pagedVouchers);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VoucherCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            try
            {
                await _voucherService.CreateAsync(dto);
                await LogActivity("CreateVoucher", "Voucher", null, $"Admin tạo voucher: {dto.Code}");
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var voucher = await _voucherService.GetByIdAsync(id);
            if (voucher == null)
                return NotFound();

            var dto = new VoucherUpdateDto
            {
                Code = voucher.Code,
                Type = voucher.Type,
                DiscountValue = voucher.DiscountValue,
                MinOrderTotal = voucher.MinOrderTotal,
                StartDate = voucher.StartDate,
                EndDate = voucher.EndDate,
                GlobalUsageLimit = voucher.GlobalUsageLimit,
                PerUserUsageLimit = voucher.PerUserUsageLimit,
                IsActive = voucher.IsActive
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VoucherUpdateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            try
            {
                await _voucherService.UpdateAsync(id, dto);
                await LogActivity("EditVoucher", "Voucher", id, $"Admin sửa voucher: {dto.Code}");
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _voucherService.DeleteAsync(id);
                await LogActivity("DeleteVoucher", "Voucher", id, $"Admin xóa voucher Id: {id}");
                TempData["SuccessMessage"] = "Voucher deleted successfully.";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LogActivity(string action, string? entity, int? entityId, string? description)
        {
            var userId = User.Identity?.Name ?? "Unknown";
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            using (var context = new PhoneStore.Data.ApplicationDbContext(HttpContext.RequestServices.GetService<Microsoft.EntityFrameworkCore.DbContextOptions<PhoneStore.Data.ApplicationDbContext>>()))
            {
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
                context.ActivityLogs.Add(log);
                await context.SaveChangesAsync();
            }
        }
    }
} 