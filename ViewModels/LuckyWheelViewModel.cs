using PhoneStore.Models;

namespace PhoneStore.ViewModels
{
    public class LuckyWheelViewModel
    {
        public bool CanSpin { get; set; }
        public LuckyWheelSpin? TodaySpin { get; set; }
        public List<Voucher> AvailablePrizes { get; set; } = new();
        public int PrizeCount { get; set; }
    }
} 