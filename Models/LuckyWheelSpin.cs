using System;

namespace PhoneStore.Models
{
    public class LuckyWheelSpin
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int? VoucherId { get; set; } // null nếu không trúng voucher
        public DateTime SpunAt { get; set; }
        public string? ResultMessage { get; set; } // mô tả giải thưởng (có thể là voucher hoặc "Chúc may mắn lần sau")
        
        // Navigation properties
        public Voucher? Voucher { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
} 