using System.Text.Json;

namespace RailwayDepot.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Необработанная ошибка: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.StatusCode = exception switch
            {
                HttpRequestException => 502,
                TimeoutException => 504,
                UnauthorizedAccessException => 401,
                ArgumentException => 400,
                _ => 500
            };

            var response = new
            {
                error = new
                {
                    message = "Произошла ошибка при обработке запроса",
                    details = context.RequestServices.GetService<IWebHostEnvironment>()?.IsDevelopment() == true
                        ? exception.Message
                        : "Обратитесь к администратору"
                }
            };

            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
