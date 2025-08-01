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
                // Chọn ngẫu nhiên một voucher
                var selectedVoucher = availablePrizes[_random.Next(availablePrizes.Count)];
                
                // Tạo UserVoucher cho user
                var userVoucher = new UserVoucher
                {
                    UserId = userId,
                    VoucherId = selectedVoucher.Id,
                    ClaimedAt = DateTime.Now,
                    RedeemedCount = 0
                };

                spin.VoucherId = selectedVoucher.Id;
                spin.ResultMessage = $"Chúc mừng! Bạn đã trúng voucher {selectedVoucher.Code} trị giá {selectedVoucher.DiscountValue:N0}₫";

                _context.UserVouchers.Add(userVoucher);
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
            var today = DateTime.Today;
            return await _context.LuckyWheelSpins
                .Include(s => s.Voucher)
                .Where(s => s.UserId == userId && s.SpunAt.Date == today)
                .FirstOrDefaultAsync();
        }
    }
} 