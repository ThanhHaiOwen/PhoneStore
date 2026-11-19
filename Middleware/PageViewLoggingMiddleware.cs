using PhoneStore.Services;

namespace PhoneStore.Middleware
{
    public class PageViewLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PageViewLoggingMiddleware> _logger;

        public PageViewLoggingMiddleware(RequestDelegate next, ILogger<PageViewLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IPageViewLogService pageViewLogService)
        {
            // Bỏ qua một số loại request không cần log
            if (ShouldSkipLogging(context))
            {
                await _next(context);
                return;
            }

            var startTime = DateTime.UtcNow;
            var originalBodyStream = context.Response.Body;

            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);

                // Chỉ log các request GET thành công (tránh dùng scoped DbContext trong Task.Run gây ObjectDisposedException)
                if (context.Response.StatusCode == 200 && HttpMethods.IsGet(context.Request.Method))
                {
                    var pageTitle = GetPageTitle(context);
                    var loadTime = (int)(DateTime.UtcNow - startTime).TotalMilliseconds;
                    try
                    {
                        await pageViewLogService.LogPageViewAsync(context, pageTitle, loadTime);
                    }
                    catch
                    {
                        // Bỏ qua lỗi phụ khi log page view (ví dụ session chưa sẵn sàng)
                    }
                }

                memoryStream.Position = 0;
                await memoryStream.CopyToAsync(originalBodyStream);
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }

        private bool ShouldSkipLogging(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();
            
            // Bỏ qua các loại request không cần log
            return path == null ||
                   path.StartsWith("/css/") ||
                   path.StartsWith("/js/") ||
                   path.StartsWith("/lib/") ||
                   path.StartsWith("/images/") ||
                   path.StartsWith("/favicon") ||
                   path.StartsWith("/_framework/") ||
                   path.StartsWith("/_blazor/") ||
                   path.Contains(".ico") ||
                   path.Contains(".css") ||
                   path.Contains(".js") ||
                   path.Contains(".png") ||
                   path.Contains(".jpg") ||
                   path.Contains(".jpeg") ||
                   path.Contains(".gif") ||
                   path.Contains(".svg") ||
                   path.Contains(".woff") ||
                   path.Contains(".woff2") ||
                   path.Contains(".ttf") ||
                   path.Contains(".eot");
        }

        private string GetPageTitle(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();
            
            if (string.IsNullOrEmpty(path))
                return "Home";

            if (path == "/" || path == "/home" || path == "/home/index")
                return "Trang chủ";
            
            if (path.StartsWith("/products"))
                return "Sản phẩm";
            
            if (path.StartsWith("/cart"))
                return "Giỏ hàng";
            
            if (path.StartsWith("/orders"))
                return "Đơn hàng";
            
            if (path.StartsWith("/account"))
                return "Tài khoản";
            
            if (path.StartsWith("/admin"))
                return "Admin Dashboard";
            
            if (path.StartsWith("/accessories"))
                return "Phụ kiện";
            
            if (path.StartsWith("/tablets"))
                return "Máy tính bảng";

            return "Trang web";
        }
    }

    public static class PageViewLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UsePageViewLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<PageViewLoggingMiddleware>();
        }
    }
} 