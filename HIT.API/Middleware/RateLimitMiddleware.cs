using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Text.Json;

namespace HIT.API.Middleware
{
    public class RateLimitMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;

        public RateLimitMiddleware(RequestDelegate next, IMemoryCache cache)
        {
            _next = next;
            _cache = cache;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.ToString().ToLower();

            // Only apply rate limiting for login or otp endpoints
            if (!path.Contains("login") && !path.Contains("otp"))
            {
                await _next(context);
                return;
            }

            // Read the body content (and reset the stream)
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;

            // Try extracting email or phone from body
            string identifier = ExtractEmailOrPhoneFromJson(body);

            if (string.IsNullOrWhiteSpace(identifier))
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                await context.Response.WriteAsync("{\"message\": \"Email or Phone is required.\"}");
                return;
            }

            var key = $"rate_limit:{identifier}:{path}";

            if (_cache.TryGetValue(key, out _))
            {
                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                await context.Response.WriteAsync("{\"message\": \"Please wait 30 seconds before trying again.\"}");
                return;
            }

            _cache.Set(key, true, TimeSpan.FromSeconds(30));
            await _next(context);
        }

        private string ExtractEmailOrPhoneFromJson(string json)
        {
            try
            {
                var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("emailOrPhone", out var emailOrPhoneProp))
                    return emailOrPhoneProp.GetString();

                if (doc.RootElement.TryGetProperty("contact", out var contactProp))
                    return contactProp.GetString();

                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
