using PhoneStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Services
{
    public interface IVoucherService
    {
        Task<Voucher> CreateAsync(VoucherCreateDto dto);
        Task<IEnumerable<Voucher>> ListAsync(FilterDto filter);
        Task<UserVoucher> ClaimAsync(string userId, string code);
        Task<VoucherValidationResult> ValidateAsync(string userId, string code, decimal cartTotal, IEnumerable<int> productIds);
        Task RedeemAsync(string userId, string code, int orderId, decimal discount);
        Task DeactivateExpiredAsync();
        Task<int> CountUserUnredeemedAsync(string userId);
        Task<IEnumerable<UserVoucher>> GetUserVouchersAsync(string userId);
        Task<IEnumerable<Voucher>> GetUserUsableVouchersAsync(string userId, decimal cartTotal);
        Task<List<VoucherDebugInfo>> GetUserVoucherDebugInfoAsync(string userId, decimal cartTotal);
        
        // New methods for edit and delete
        Task<Voucher?> GetByIdAsync(int id);
        Task<Voucher> UpdateAsync(int id, VoucherUpdateDto dto);
        Task DeleteAsync(int id);
    }

    public class VoucherCreateDto : IValidatableObject
    {
        [Required(ErrorMessage = "Mã voucher là bắt buộc")]
        [StringLength(50, ErrorMessage = "Mã voucher không được vượt quá 50 ký tự")]
        public string Code { get; set; } = null!;
        
        public VoucherType Type { get; set; }
        
        [Required(ErrorMessage = "Giá trị giảm là bắt buộc")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá trị giảm phải lớn hơn 0")]
        public decimal DiscountValue { get; set; }
        
        [Required(ErrorMessage = "Tổng đơn hàng tối thiểu là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Tổng đơn hàng tối thiểu phải lớn hơn hoặc bằng 0")]
        public decimal MinOrderTotal { get; set; }
        
        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc")]
        public DateTime EndDate { get; set; }
        
        [Required(ErrorMessage = "Giới hạn sử dụng toàn cục là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Giới hạn sử dụng toàn cục phải lớn hơn 0")]
        public int GlobalUsageLimit { get; set; }
        
        [Required(ErrorMessage = "Giới hạn sử dụng mỗi người là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Giới hạn sử dụng mỗi người phải lớn hơn 0")]
        public int PerUserUsageLimit { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "Ngày kết thúc phải sau ngày bắt đầu",
                    new[] { nameof(EndDate) });
            }
        }
    }

    public class VoucherUpdateDto : IValidatableObject
    {
        [Required(ErrorMessage = "Mã voucher là bắt buộc")]
        [StringLength(50, ErrorMessage = "Mã voucher không được vượt quá 50 ký tự")]
        public string Code { get; set; } = null!;
        
        public VoucherType Type { get; set; }
        
        [Required(ErrorMessage = "Giá trị giảm là bắt buộc")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá trị giảm phải lớn hơn 0")]
        public decimal DiscountValue { get; set; }
        
        [Required(ErrorMessage = "Tổng đơn hàng tối thiểu là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Tổng đơn hàng tối thiểu phải lớn hơn hoặc bằng 0")]
        public decimal MinOrderTotal { get; set; }
        
        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc")]
        public DateTime EndDate { get; set; }
        
        [Required(ErrorMessage = "Giới hạn sử dụng toàn cục là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Giới hạn sử dụng toàn cục phải lớn hơn 0")]
        public int GlobalUsageLimit { get; set; }
        
        [Required(ErrorMessage = "Giới hạn sử dụng mỗi người là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Giới hạn sử dụng mỗi người phải lớn hơn 0")]
        public int PerUserUsageLimit { get; set; }
        
        public bool IsActive { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "Ngày kết thúc phải sau ngày bắt đầu",
                    new[] { nameof(EndDate) });
            }
        }
    }

    public class FilterDto
    {
        public bool? IsActive { get; set; }
        public string? Search { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }

    public class VoucherValidationResult
    {
        public bool IsValid { get; set; }
        public string? Error { get; set; }
        public decimal DiscountAmount { get; set; }
        public Voucher? Voucher { get; set; }
    }
} 