using System.Collections.Concurrent;

namespace PhoneStore.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly ConcurrentDictionary<string, Queue<DateTime>> _requests = new();
        private static DateTime _lastCleanup = DateTime.UtcNow;

        private static readonly (string PathPrefix, int MaxRequests, TimeSpan Window)[] Rules =
        {
            ("/account/login", 15, TimeSpan.FromMinutes(5)),
            ("/account/register", 10, TimeSpan.FromMinutes(10)),
            ("/account/verifyotp", 10, TimeSpan.FromMinutes(5)),
            ("/luckywheel/spin", 10, TimeSpan.FromMinutes(1)),
            ("/orders/checkout", 12, TimeSpan.FromMinutes(5))
        };

        public RateLimitingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (HttpMethods.IsPost(context.Request.Method))
            {
                var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
                foreach (var rule in Rules)
                {
                    if (path.StartsWith(rule.PathPrefix, StringComparison.Ordinal))
                    {
                        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        var key = $"{rule.PathPrefix}:{ip}";
                        var now = DateTime.UtcNow;

                        var queue = _requests.GetOrAdd(key, _ => new Queue<DateTime>());
                        bool blocked = false;
                        lock (queue)
                        {
                            while (queue.Count > 0 && now - queue.Peek() > rule.Window)
                            {
                                queue.Dequeue();
                            }

                            if (queue.Count >= rule.MaxRequests)
                            {
                                blocked = true;
                            }
                            else
                            {
                                queue.Enqueue(now);
                            }
                        }

                        if (now - _lastCleanup > TimeSpan.FromMinutes(15))
                        {
                            _lastCleanup = now;
                            foreach (var k in _requests.Keys)
                            {
                                if (_requests.TryGetValue(k, out var q))
                                {
                                    lock (q)
                                    {
                                        if (q.Count == 0 || now - q.Last() > TimeSpan.FromMinutes(15))
                                        {
                                            _requests.TryRemove(k, out _);
                                        }
                                    }
                                }
                            }
                        }

                        if (blocked)
                        {
                            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                            context.Response.Headers["Retry-After"] = ((int)rule.Window.TotalSeconds).ToString();
                            var acceptsJson = context.Request.Headers["Accept"].ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);
                            if (acceptsJson)
                            {
                                context.Response.ContentType = "application/json; charset=utf-8";
                                await context.Response.WriteAsync("{\"success\":false,\"message\":\"Bạn thao tác quá nhanh. Vui lòng thử lại sau ít phút.\"}");
                            }
                            else
                            {
                                context.Response.ContentType = "text/plain; charset=utf-8";
                                await context.Response.WriteAsync("Bạn gửi quá nhiều yêu cầu. Vui lòng thử lại sau ít phút.");
                            }
                            return;
                        }
                        break;
                    }
                }
            }

            await _next(context);
        }
    }

    public static class RateLimitingMiddlewareExtensions
    {
        public static IApplicationBuilder UseSimpleRateLimiting(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RateLimitingMiddleware>();
        }
    }
}
