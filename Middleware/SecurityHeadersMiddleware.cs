namespace PhoneStore.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;

                // Chống MIME-type sniffing
                headers["X-Content-Type-Options"] = "nosniff";

                // Chống Clickjacking
                headers["X-Frame-Options"] = "SAMEORIGIN";

                // Bảo vệ thông tin Referrer khi mở liên kết ngoài
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

                // Tắt quyền truy cập phần cứng không cần thiết
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";

                // Content Security Policy (tương thích Bootstrap, FontAwesome, Swiper, Chart.js, Google Fonts)
                headers["Content-Security-Policy"] =
                    "default-src 'self'; " +
                    "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                    "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://cdnjs.cloudflare.com https://fonts.googleapis.com; " +
                    "font-src 'self' data: https://cdnjs.cloudflare.com https://fonts.gstatic.com; " +
                    "img-src 'self' data: blob: https:; " +
                    "connect-src 'self' https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                    "object-src 'none'; " +
                    "base-uri 'self'; " +
                    "frame-ancestors 'self';";

                // Ẩn thông tin framework server
                headers.Remove("X-Powered-By");
                headers.Remove("Server");

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }

    public static class SecurityHeadersMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityHeadersMiddleware>();
        }
    }
}
