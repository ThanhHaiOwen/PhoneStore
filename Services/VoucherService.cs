using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneStore.Services
{
    public class VoucherService : IVoucherService
    {
        private readonly ApplicationDbContext _db;
        public VoucherService(ApplicationDbContext db) => _db = db;

        public async Task<Voucher> CreateAsync(VoucherCreateDto dto)
        {
            var voucher = new Voucher
            {
                Code = dto.Code,
                Type = dto.Type,
                DiscountValue = dto.DiscountValue,
                MinOrderTotal = dto.MinOrderTotal,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                GlobalUsageLimit = dto.GlobalUsageLimit,
                PerUserUsageLimit = dto.PerUserUsageLimit,
                IsActive = true,
                UsedCount = 0
            };
            _db.Vouchers.Add(voucher);
            await _db.SaveChangesAsync();
            return voucher;
        }

        public async Task<IEnumerable<Voucher>> ListAsync(FilterDto filter)
        {
            var q = _db.Vouchers.AsQueryable();
            if (filter.IsActive.HasValue)
                q = q.Where(v => v.IsActive == filter.IsActive.Value);
            if (!string.IsNullOrEmpty(filter.Search))
                q = q.Where(v => v.Code.Contains(filter.Search));
            if (filter.Page.HasValue && filter.PageSize.HasValue)
                q = q.Skip((filter.Page.Value - 1) * filter.PageSize.Value).Take(filter.PageSize.Value);
            return await q.ToListAsync();
        }

        public async Task<UserVoucher> ClaimAsync(string userId, string code)
        {
            var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == code && v.IsActive);
            if (voucher == null)
                throw new Exception("Voucher not found or inactive.");
            if (voucher.StartDate > DateTime.UtcNow || voucher.EndDate < DateTime.UtcNow)
                throw new Exception("Voucher not valid at this time.");
            if (voucher.UsedCount >= voucher.GlobalUsageLimit)
                throw new Exception("Voucher usage limit reached.");
            var userVoucher = await _db.UserVouchers.FirstOrDefaultAsync(uv => uv.UserId == userId && uv.VoucherId == voucher.Id);
            if (userVoucher != null)
                throw new Exception("You have already claimed this voucher.");
            userVoucher = new UserVoucher
            {
                UserId = userId,
                VoucherId = voucher.Id,
                ClaimedAt = DateTime.UtcNow,
                RedeemedCount = 0
            };
            _db.UserVouchers.Add(userVoucher);
            await _db.SaveChangesAsync();
            return userVoucher;
        }

        public async Task<VoucherValidationResult> ValidateAsync(string userId, string code, decimal cartTotal, IEnumerable<int> productIds)
        {
            var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == code && v.IsActive);
            if (voucher == null)
                return new VoucherValidationResult { IsValid = false, Error = "Voucher not found or inactive." };
            if (voucher.StartDate > DateTime.UtcNow || voucher.EndDate < DateTime.UtcNow)
                return new VoucherValidationResult { IsValid = false, Error = "Voucher not valid at this time." };
            if (voucher.UsedCount >= voucher.GlobalUsageLimit)
                return new VoucherValidationResult { IsValid = false, Error = "Voucher usage limit reached." };
            if (cartTotal < voucher.MinOrderTotal)
                return new VoucherValidationResult { IsValid = false, Error = "Order total does not meet minimum required for this voucher." };
            var userVoucher = await _db.UserVouchers.FirstOrDefaultAsync(uv => uv.UserId == userId && uv.VoucherId == voucher.Id);
            if (userVoucher == null)
                return new VoucherValidationResult { IsValid = false, Error = "You have not claimed this voucher." };
            if (userVoucher.RedeemedCount >= voucher.PerUserUsageLimit)
                return new VoucherValidationResult { IsValid = false, Error = "You have used this voucher the maximum number of times." };
            decimal discount = voucher.Type == VoucherType.FixedAmount
                ? voucher.DiscountValue
                : Math.Round(cartTotal * voucher.DiscountValue / 100, 2);
            return new VoucherValidationResult
            {
                IsValid = true,
                DiscountAmount = discount,
                Voucher = voucher
            };
        }

        public async Task RedeemAsync(string userId, string code, int orderId, decimal discount)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == code && v.IsActive);
            if (voucher == null)
                throw new Exception("Voucher not found or inactive.");
            var userVoucher = await _db.UserVouchers.FirstOrDefaultAsync(uv => uv.UserId == userId && uv.VoucherId == voucher.Id);
            if (userVoucher == null)
                throw new Exception("You have not claimed this voucher.");
            voucher.UsedCount++;
            userVoucher.RedeemedCount++;
            _db.VoucherRedemptions.Add(new VoucherRedemption
            {
                UserVoucherId = userVoucher.Id,
                OrderId = orderId,
                RedeemedAt = DateTime.UtcNow,
                DiscountApplied = discount
            });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        public async Task DeactivateExpiredAsync()
        {
            var now = DateTime.UtcNow;
            var expired = await _db.Vouchers.Where(v => v.IsActive && v.EndDate < now).ToListAsync();
            foreach (var v in expired)
                v.IsActive = false;
            await _db.SaveChangesAsync();
        }

        public async Task<int> CountUserUnredeemedAsync(string userId)
        {
            return await _db.UserVouchers
                .Include(uv => uv.Voucher)
                .CountAsync(uv => uv.UserId == userId && uv.Voucher.IsActive && uv.RedeemedCount < uv.Voucher.PerUserUsageLimit);
        }

        public async Task<IEnumerable<UserVoucher>> GetUserVouchersAsync(string userId)
        {
            return await _db.UserVouchers
                .Include(uv => uv.Voucher)
                .Where(uv => uv.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Voucher>> GetUserUsableVouchersAsync(string userId, decimal cartTotal)
        {
            var now = DateTime.UtcNow;
            return await _db.UserVouchers
                .Include(uv => uv.Voucher)
                .Where(uv => uv.UserId == userId 
                    && uv.Voucher.IsActive 
                    && uv.Voucher.StartDate <= now 
                    && uv.Voucher.EndDate >= now
                    && uv.Voucher.UsedCount < uv.Voucher.GlobalUsageLimit
                    && uv.RedeemedCount < uv.Voucher.PerUserUsageLimit
                    && cartTotal >= uv.Voucher.MinOrderTotal)
                .Select(uv => uv.Voucher)
                .ToListAsync();
        }

        public async Task<List<VoucherDebugInfo>> GetUserVoucherDebugInfoAsync(string userId, decimal cartTotal)
        {
            var now = DateTime.UtcNow;
            var userVouchers = await _db.UserVouchers
                .Include(uv => uv.Voucher)
                .Where(uv => uv.UserId == userId)
                .ToListAsync();

            var debugInfo = new List<VoucherDebugInfo>();
            
            foreach (var uv in userVouchers)
            {
                var isActive = uv.Voucher.IsActive;
                var isInDateRange = uv.Voucher.StartDate <= now && uv.Voucher.EndDate >= now;
                var isUnderGlobalLimit = uv.Voucher.UsedCount < uv.Voucher.GlobalUsageLimit;
                var isUnderUserLimit = uv.RedeemedCount < uv.Voucher.PerUserUsageLimit;
                var meetsMinTotal = cartTotal >= uv.Voucher.MinOrderTotal;
                
                var isUsable = isActive && isInDateRange && isUnderGlobalLimit && isUnderUserLimit && meetsMinTotal;
                
                debugInfo.Add(new VoucherDebugInfo
                {
                    Voucher = uv.Voucher,
                    UserVoucher = uv,
                    IsActive = isActive,
                    IsInDateRange = isInDateRange,
                    IsUnderGlobalLimit = isUnderGlobalLimit,
                    IsUnderUserLimit = isUnderUserLimit,
                    MeetsMinTotal = meetsMinTotal,
                    IsUsable = isUsable,
                    CartTotal = cartTotal,
                    CurrentTime = now
                });
            }
            
            return debugInfo;
        }

        public async Task<Voucher?> GetByIdAsync(int id)
        {
            return await _db.Vouchers.FindAsync(id);
        }

        public async Task<Voucher> UpdateAsync(int id, VoucherUpdateDto dto)
        {
            var voucher = await _db.Vouchers.FindAsync(id);
            if (voucher == null)
                throw new Exception("Voucher not found.");

            var existingVoucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == dto.Code && v.Id != id);
            if (existingVoucher != null)
                throw new Exception("Voucher code already exists.");

            voucher.Code = dto.Code;
            voucher.Type = dto.Type;
            voucher.DiscountValue = dto.DiscountValue;
            voucher.MinOrderTotal = dto.MinOrderTotal;
            voucher.StartDate = dto.StartDate;
            voucher.EndDate = dto.EndDate;
            voucher.GlobalUsageLimit = dto.GlobalUsageLimit;
            voucher.PerUserUsageLimit = dto.PerUserUsageLimit;
            voucher.IsActive = dto.IsActive;

            await _db.SaveChangesAsync();
            return voucher;
        }

        public async Task DeleteAsync(int id)
        {
            var voucher = await _db.Vouchers.FindAsync(id);
            if (voucher == null)
                throw new Exception("Voucher not found.");

            // Kiểm tra xem voucher đã được sử dụng chưa
            if (voucher.UsedCount > 0)
                throw new Exception($"Không thể xóa voucher '{voucher.Code}' vì đã được sử dụng {voucher.UsedCount} lần.");

            // Kiểm tra xem voucher đã được người dùng claim chưa
            var userVouchers = await _db.UserVouchers
                .Where(uv => uv.VoucherId == id)
                .ToListAsync();
            
            if (userVouchers.Any())
            {
                var claimedCount = userVouchers.Count;
                throw new Exception($"Không thể xóa voucher '{voucher.Code}' vì đã được {claimedCount} người dùng claim.");
            }

            _db.Vouchers.Remove(voucher);
            await _db.SaveChangesAsync();
        }
    }

    public class VoucherDebugInfo
    {
        public Voucher Voucher { get; set; } = null!;
        public UserVoucher UserVoucher { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool IsInDateRange { get; set; }
        public bool IsUnderGlobalLimit { get; set; }
        public bool IsUnderUserLimit { get; set; }
        public bool MeetsMinTotal { get; set; }
        public bool IsUsable { get; set; }
        public decimal CartTotal { get; set; }
        public DateTime CurrentTime { get; set; }
    }
} 