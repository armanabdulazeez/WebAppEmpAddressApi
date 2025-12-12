using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace WebAppEmpAddressApi.Middlewares
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string apiheader = "api-key";

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context,IConfiguration configuration)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                await _next(context);
                return;
            }

            var expectedKey = configuration["ApiKey"];
            var providedKey=context.Request.Headers[apiheader].FirstOrDefault();
            
            if(string.IsNullOrEmpty(providedKey) || providedKey != expectedKey)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid or missing API key");
                return;
            }
            await _next(context);
        }

    }
}
