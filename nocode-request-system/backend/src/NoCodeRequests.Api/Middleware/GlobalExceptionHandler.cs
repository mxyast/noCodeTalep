using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NoCodeRequests.Application.Exceptions;

namespace NoCodeRequests.Api.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Hata yakalandı: {Message}", exception.Message);

        var (statusCode, title) = exception switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Yetkisiz erişim"),
            ForbiddenAccessException => (StatusCodes.Status403Forbidden, "Yetkisiz işlem"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Geçersiz istek"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "İş kuralı hatası"),
            _ => (StatusCodes.Status500InternalServerError, "Sunucu hatası")
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message
        }, cancellationToken);

        return true;
    }
}