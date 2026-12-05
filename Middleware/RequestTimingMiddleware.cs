using System.Diagnostics;

namespace Libreria.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await _next(context);   // deja pasar la petición por el resto del pipeline
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("[RENDIMIENTO] {Metodo} {Ruta} -> {Estado} en {Ms} ms",
                context.Request.Method, context.Request.Path,
                context.Response.StatusCode, sw.ElapsedMilliseconds);
        }
    }
}
