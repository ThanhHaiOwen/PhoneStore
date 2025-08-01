using System.ComponentModel.DataAnnotations;

namespace PhoneStore.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Tên")]
        [Required(ErrorMessage = "Tên là bắt buộc")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Họ")]
        [Required(ErrorMessage = "Họ là bắt buộc")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        [Display(Name = "Thành phố")]
        public string? City { get; set; }

        [Display(Name = "Quốc gia")]
        public string? Country { get; set; }

        [Display(Name = "Mã bưu điện")]
        public string? PostalCode { get; set; }

        [Display(Name = "Ảnh đại diện hiện tại")]
        public string? CurrentAvatar { get; set; }

        [Display(Name = "Ảnh đại diện mới")]
        [DataType(DataType.Upload)]
        public IFormFile? NewAvatar { get; set; }
    }
} 