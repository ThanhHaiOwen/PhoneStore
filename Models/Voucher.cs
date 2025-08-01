using System;
using System.Collections.Generic;

namespace PhoneStore.Models
{
    public enum VoucherType
    {
        FixedAmount,
        Percent
    }

    public class Voucher
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public VoucherType Type { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal MinOrderTotal { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int GlobalUsageLimit { get; set; }
        public int PerUserUsageLimit { get; set; }
        public bool IsActive { get; set; }
        public int UsedCount { get; set; }
        public ICollection<UserVoucher> UserVouchers { get; set; } = null!;
    }

    public class UserVoucher
    {
        public int Id { get; set; }
        public int VoucherId { get; set; }
        public string UserId { get; set; } = null!;
        public int RedeemedCount { get; set; }
        public DateTime ClaimedAt { get; set; }
        public Voucher Voucher { get; set; } = null!;
        public ICollection<VoucherRedemption> Redemptions { get; set; } = null!;
    }

    public class VoucherRedemption
    {
        public int Id { get; set; }
        public int UserVoucherId { get; set; }
        public int OrderId { get; set; }
        public DateTime RedeemedAt { get; set; }
        public decimal DiscountApplied { get; set; }
        public UserVoucher UserVoucher { get; set; } = null!;
    }
} 