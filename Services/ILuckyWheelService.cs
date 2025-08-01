using PhoneStore.Models;

namespace PhoneStore.Services
{
    public interface ILuckyWheelService
    {
        Task<List<Voucher>> GetAvailablePrizesAsync();
        Task<LuckyWheelSpin> SpinAsync(string userId);
        Task<bool> CanUserSpinAsync(string userId);
        Task<LuckyWheelSpin?> GetTodaySpinAsync(string userId);
    }
} 