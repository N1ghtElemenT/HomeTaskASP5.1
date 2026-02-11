using BookStoreApi.Data;

namespace BookStoreApi.Middleware
{
    public class BookExistsMiddleware
    {
        private readonly RequestDelegate _next;

        public BookExistsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var method = context.Request.Method;
            var path = context.Request.Path.Value?.ToLower();

            if (method == "GET" && path != null && path.StartsWith("/books/"))
            {
                var idPart = path.Split('/').Last();

                if (!int.TryParse(idPart, out int id))
                {
                    context.Response.StatusCode = 400;
                    return;
                }

                var book = BookRepository.Books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                context.Items["Book"] = book;
            }

            await _next(context);
        }
    }
}
