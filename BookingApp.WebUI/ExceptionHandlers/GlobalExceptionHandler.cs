using BookingApp.BusinessLayer.Base;
using BookingApp.DtoLayer.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace BookingApp.WebUI.ExceptionHandlers
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "Beklenmeyen hata yakalandı {Message}", exception.Message); //Tüm teknik detayı ve inner exception u konsola yazdırmış oluyoruz bu satırla.

            (int statusCode, string Message) = exception switch
            {
                ExternalApiQuotaException => (StatusCodes.Status429TooManyRequests, "Otel arama kotası geçici olarak doldu. Lütfen daha sonra tekrar deneyiniz"),
                ExternalApiAuthException => (StatusCodes.Status502BadGateway, "Kimlik doğrulama başarısız oldu"),
                ExternalServiceException => (StatusCodes.Status503ServiceUnavailable, "Otel sağlayıcı servise şu anda geçici olarak ulaşılamıyor. Lütfen birkaç dakika sonra tekrar deneyin."),
                _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir teknik aksaklık oluştu lütfen tekrar deneyin")
            };

            var acceptJson = httpContext.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase) || httpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if(acceptJson)
            {
                httpContext.Response.StatusCode = statusCode;
                await httpContext.Response.WriteAsJsonAsync(BaseResult<object>.Fail(Message),cancellationToken);
                return true;
            }

            httpContext.Items["ErrorMessage"] = Message;
            return false;

        }
    }
}
