using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class PageViewLog
    {
        public int Id { get; set; }
        
        [Required]
        public string PageUrl { get; set; } = string.Empty;
        
        [Required]
        public string PageTitle { get; set; } = string.Empty;
        
        public string? UserAgent { get; set; }
        
        public string? IpAddress { get; set; }
        
        public string? UserId { get; set; }
        
        public string? UserName { get; set; }
        
        public string? SessionId { get; set; }
        
        public string? Referrer { get; set; }
        
        public DateTime ViewedAt { get; set; } = DateTime.Now;
        
        // Thông tin bổ sung
        public string? Browser { get; set; }
        
        public string? OperatingSystem { get; set; }
        
        public string? DeviceType { get; set; }
        
        public string? Country { get; set; }
        
        public string? City { get; set; }
        
        // Thời gian xử lý trang (milliseconds)
        public int? PageLoadTime { get; set; }
        
        // Kích thước màn hình
        public string? ScreenResolution { get; set; }
        
        // Ngôn ngữ trình duyệt
        public string? Language { get; set; }
        
        // Thời gian ở lại trang (seconds)
        public int? TimeOnPage { get; set; }
        
        // Số lần click
        public int? ClickCount { get; set; }
        
        // Scroll depth (phần trăm trang đã scroll)
        public int? ScrollDepth { get; set; }
    }
} 