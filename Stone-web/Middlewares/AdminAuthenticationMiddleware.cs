using Microsoft.AspNetCore.Http;
using Stone_web.Services;
using System.Threading.Tasks;

namespace Stone_web.Middlewares
{
    public class AdminAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AdminAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/admin/login") || 
                context.Request.Path.StartsWithSegments("/admin/logout") ||
                !context.Request.Path.StartsWithSegments("/admin"))
            {
                await _next(context);
                return;
            }

            var jwtService = context.RequestServices.GetRequiredService<IJwtService>();

            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                var principal = jwtService.ValidateToken(token);
                
                if (principal != null)
                {
                    context.User = principal;
                    await _next(context);
                    return;
                }
            }

            var tokenFromCookie = context.Request.Cookies["AdminToken"];
            if (!string.IsNullOrEmpty(tokenFromCookie))
            {
                var principal = jwtService.ValidateToken(tokenFromCookie);
                if (principal != null)
                {
                    context.User = principal;
                    await _next(context);
                    return;
                }
            }

            if (context.Request.Path.StartsWithSegments("/admin"))
            {
                context.Response.Redirect("/admin/login");
                return;
            }

            await _next(context);
        }
    }
}
