using Microsoft.AspNetCore.Http;

namespace PhoneStore.Middleware;

public class ThemeMiddleware
{
    private readonly RequestDelegate _next;

    public ThemeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Get theme from cookie or default to 'light'
        var theme = context.Request.Cookies["theme"] ?? "light";
        
        // Store theme in HttpContext.Items for controllers to access
        context.Items["Theme"] = theme;
        
        await _next(context);
    }
}

// Extension method for easy middleware registration
public static class ThemeMiddlewareExtensions
{
    public static IApplicationBuilder UseThemeMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ThemeMiddleware>();
    }
} 