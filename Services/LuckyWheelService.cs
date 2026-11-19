using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;

namespace PhoneStore.Services
{
    public class LuckyWheelService : ILuckyWheelService
    {
        private readonly ApplicationDbContext _context;
        private readonly Random _random;

        public LuckyWheelService(ApplicationDbContext context)
        {
            _context = context;
            _random = new Random();
        }

        public async Task<List<Voucher>> GetAvailablePrizesAsync()
        {
            var today = DateTime.Today;
            
            return await _context.Vouchers
                .Where(v => v.IsActive && 
                           v.StartDate <= today && 
                           v.EndDate >= today &&
                           v.UsedCount < v.GlobalUsageLimit)
                .ToListAsync();
        }

        public async Task<LuckyWheelSpin> SpinAsync(string userId)
        {
            // Đảm bảo user tồn tại trong DB (tránh lỗi FOREIGN KEY khi cookie cũ)
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new InvalidOperationException("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại để quay thưởng.");
            }

            // Kiểm tra xem user đã quay hôm nay chưa
            var todaySpin = await GetTodaySpinAsync(userId);
            if (todaySpin != null)
            {
                throw new InvalidOperationException("Bạn đã quay may mắn hôm nay rồi!");
            }

            var availablePrizes = await GetAvailablePrizesAsync();
            
            // Tạo spin record
            var spin = new LuckyWheelSpin
            {
                UserId = userId,
                SpunAt = DateTime.Now
            };

            if (availablePrizes.Any())
            {
                // Ưu tiên chọn voucher mà user chưa có trong Kho Voucher
                var existingVoucherIds = await _context.UserVouchers
                    .Where(uv => uv.UserId == userId)
                    .Select(uv => uv.VoucherId)
                    .ToListAsync();

                var preferredPool = availablePrizes.Where(v => !existingVoucherIds.Contains(v.Id)).ToList();
                var pool = preferredPool.Any() ? preferredPool : availablePrizes;
                var selectedVoucher = pool[_random.Next(pool.Count)];

                // Chỉ thêm UserVoucher nếu user chưa sở hữu mã này
                if (!existingVoucherIds.Contains(selectedVoucher.Id))
                {
                    _context.UserVouchers.Add(new UserVoucher
                    {
                        UserId = userId,
                        VoucherId = selectedVoucher.Id,
                        ClaimedAt = DateTime.Now,
                        RedeemedCount = 0
                    });
                }

                spin.VoucherId = selectedVoucher.Id;
                spin.Voucher = selectedVoucher;
                var discountText = selectedVoucher.Type == VoucherType.Percent
                    ? $"{selectedVoucher.DiscountValue:0.##}%"
                    : $"{selectedVoucher.DiscountValue:N0}₫";
                spin.ResultMessage = $"Chúc mừng! Bạn đã trúng mã {selectedVoucher.Code} giảm {discountText}";
            }
            else
            {
                // Không có voucher nào, trúng "Chúc may mắn lần sau"
                spin.ResultMessage = "Chúc may mắn lần sau!";
            }

            _context.LuckyWheelSpins.Add(spin);
            await _context.SaveChangesAsync();

            return spin;
        }

        public async Task<bool> CanUserSpinAsync(string userId)
        {
            var todaySpin = await GetTodaySpinAsync(userId);
            return todaySpin == null;
        }

        public async Task<LuckyWheelSpin?> GetTodaySpinAsync(string userId)
        {
            var startOfDay = DateTime.Today;
            var endOfDay = startOfDay.AddDays(1);
            return await _context.LuckyWheelSpins
                .Include(s => s.Voucher)
                .Where(s => s.UserId == userId && s.SpunAt >= startOfDay && s.SpunAt < endOfDay)
                .OrderByDescending(s => s.SpunAt)
                .FirstOrDefaultAsync();
        }
    }
} 