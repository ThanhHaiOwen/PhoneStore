using Microsoft.AspNetCore.Http;

namespace PhoneStore.Helpers
{
    public static class FileUploadValidator
    {
        private const long MaxImageBytes = 5 * 1024 * 1024; // 5 MB
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif"
        };

        public static (bool IsValid, string? ErrorMessage, string SafeExtension) ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return (false, "File ảnh trống.", string.Empty);
            }

            if (file.Length > MaxImageBytes)
            {
                return (false, "Kích thước ảnh tối đa là 5MB.", string.Empty);
            }

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            {
                return (false, "Chỉ chấp nhận ảnh định dạng JPG, PNG, WebP hoặc GIF.", string.Empty);
            }

            // Kiểm tra magic bytes (header thực của file) để chặn file giả mạo đuôi ảnh (SVG/HTML/EXE)
            var header = new byte[12];
            using var stream = file.OpenReadStream();
            var bytesRead = stream.Read(header, 0, header.Length);
            if (bytesRead < 4)
            {
                return (false, "File ảnh không hợp lệ.", string.Empty);
            }

            bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
            bool isGif = header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38;
            bool isWebp = bytesRead >= 12 &&
                          header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                          header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;

            if (!isJpeg && !isPng && !isGif && !isWebp)
            {
                return (false, "Nội dung file không khớp định dạng ảnh hợp lệ.", string.Empty);
            }

            return (true, null, ext.ToLowerInvariant());
        }
    }
}
