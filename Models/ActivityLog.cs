using System;
using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }

        public string? UserId { get; set; }
        public string? UserName { get; set; }

        [Required]
        public string Action { get; set; } = string.Empty; // Ví dụ: "CreateOrder", "CancelOrder", "ConfirmReceived"

        public string? Entity { get; set; } // Ví dụ: "Order", "Product"
        public int? EntityId { get; set; }

        public string? Description { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        public string? IpAddress { get; set; }
    }
} 