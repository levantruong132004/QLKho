namespace QLKho.Middleware
{
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";
            
            // Allow access to login page, test pages and static files
            if (path.Contains("/account/login") || 
                path.Contains("/idtest") ||
                path.Contains("/test") ||
                path.Contains("/css") || 
                path.Contains("/js") || 
                path.Contains("/lib") ||
                path.Contains("/images"))
            {
                await _next(context);
                return;
            }

            // Check if user is logged in
            var userId = context.Session.GetString("UserId");
            var userRole = context.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId))
            {
                context.Response.Redirect("/Account/Login");
                return;
            }

            // Admin has access to everything
            if (userRole == "admin")
            {
                await _next(context);
                return;
            }

            // Cashier restrictions
            if (userRole == "cashier")
            {
                var restrictedPaths = new[]
                {
                    "/category",
                    "/supplier",
                    "/accountmanage",
                    "/report",
                    "/backup",
                    "/import"
                };

                if (restrictedPaths.Any(p => path.Contains(p)))
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Không có quyền truy cập");
                    return;
                }
            }

            await _next(context);
        }
    }

    public static class AuthorizationMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthorizationMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthorizationMiddleware>();
        }
    }
}
