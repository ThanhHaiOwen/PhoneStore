using System.ComponentModel.DataAnnotations;

namespace PhoneStore.ViewModels
{
    public class OtpViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Mã xác thực OTP")]
        public string OtpCode { get; set; }
    }
} 