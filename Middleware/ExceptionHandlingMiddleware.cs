using System.Net;
using System.Text.Json;
using WarehouseSystem.Exceptions;

namespace WarehouseSystem.Middleware;

// Globalna obsługa błędów: zamiast try-catch w każdym endpoincie,
// middleware łapie wyjątki z całej aplikacji i zamienia je na czytelny JSON
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        HttpStatusCode code;
        string message;

        // Mapowanie własnych wyjątków na kody HTTP
        switch (exception)
        {
            case NotFoundException:
                code = HttpStatusCode.NotFound;       // 404
                message = exception.Message;
                break;
            case DomainException:
                code = HttpStatusCode.BadRequest;     // 400 – złamanie reguły biznesowej
                message = exception.Message;
                break;
            default:
                code = HttpStatusCode.InternalServerError; // 500 – nieprzewidziany błąd
                message = "Wystąpił nieoczekiwany błąd serwera.";
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var payload = JsonSerializer.Serialize(new { status = (int)code, error = message });
        return context.Response.WriteAsync(payload);
    }
}
