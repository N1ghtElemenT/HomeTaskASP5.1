namespace BookStoreApi.Middleware
{
    public class AdminOnlyMiddleware
    {
        private readonly RequestDelegate _next;

        public AdminOnlyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var method = context.Request.Method;
            var path = context.Request.Path.Value?.ToLower();

            bool isProtected =
                (method == "POST" && path == "/books") ||
                (method == "DELETE" && path != null && path.StartsWith("/books/"));

            if (isProtected)
            {
                var role = context.Request.Headers["x-user-role"].ToString();

                if (role != "admin")
                {
                    context.Response.StatusCode = 403;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("{\"error\": \"Access denied\"}");
                    return;
                }
            }

            await _next(context);
        }
    }
}
