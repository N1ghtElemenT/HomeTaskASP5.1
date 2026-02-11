using BookStoreApi.Middleware;

namespace BookStoreApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<AdminOnlyMiddleware>();
            app.UseMiddleware<BookExistsMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}
