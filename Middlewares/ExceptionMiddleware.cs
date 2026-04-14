using System.Net;
using System.Text.Json;

namespace GymApi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Intenta ejecutar la petición normalmente
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error no controlado en la API.");
                await HandleExceptionAsync(context, ex); // Si algo explota, lo captura aquí
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var result = JsonSerializer.Serialize(new 
            { 
                error = "Ha ocurrido un error interno en el servidor del gimnasio.", 
                detalle = exception.Message // En producción, esto no se muestra, pero para tu trabajo es útil
            });

            return context.Response.WriteAsync(result);
        }
    }
}