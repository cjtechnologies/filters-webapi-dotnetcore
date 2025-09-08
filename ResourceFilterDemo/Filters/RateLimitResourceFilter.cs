using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace ResourceFilterDemo.Filters
{
    // This class implements an asynchronous resource filter for rate limiting API requests by client IP address
    public class RateLimitResourceFilter : IAsyncResourceFilter
    {
        // Injected memory cache instance used to track request counts per client IP
        private readonly IMemoryCache _cache;
        // Maximum allowed requests per minute per client IP
        private readonly int _maxRequestsPerMinute = 5;
        // Constructor receives IMemoryCache via dependency injection
        public RateLimitResourceFilter(IMemoryCache cache)
        {
            _cache = cache;
        }

        // This async method runs before the action method executes
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            // Get the client's IP address as a string; fallback to "unknown" if not found
            var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            // Compose a unique cache key per IP to track request count
            var cacheKey = $"RateLimit_{ip}";
            // Try to get current request count for this IP from cache; default to 0 if not present
            var requestCount = _cache.Get<int?>(cacheKey) ?? 0;
            // Check if the client has already reached or exceeded the request limit
            if (requestCount >= _maxRequestsPerMinute)
            {
                // Build a JSON error response indicating too many requests
                var errorResponse = new
                {
                    Status = 429,
                    Message = "Too Many Requests. Please try again later."
                };
                // Set the HTTP response immediately with 429 status and the error message
                context.Result = new JsonResult(errorResponse)
                {
                    StatusCode = 429
                };
                // Short-circuit the request pipeline; do not execute action or other filters
                return;
            }
            else
            {
                // Increment the request count and store it back in cache with a 1-minute expiration
                _cache.Set(cacheKey, requestCount + 1, TimeSpan.FromMinutes(1));
            }
            // If rate limit not exceeded, proceed with the request execution pipeline
            await next();
        }
    }
}
