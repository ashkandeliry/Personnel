using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
namespace HRBoxLibrary.Helper.Middleware
{
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;   
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                // اگر وضعیت خطایی بود ولی Exception نداشتیم (مثلا 404)
                if (context.Response.StatusCode >= 400 && context.Response.StatusCode < 600 && !context.Response.HasStarted)
                {
                    await HandleErrorAsync(context, null);
                }
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(context, ex);
            }
        }

        private async Task HandleErrorAsync(HttpContext context, Exception? exception)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogWarning("Cannot write error response because response has already started.");
                return;
            }

            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)(exception != null ? HttpStatusCode.InternalServerError : (HttpStatusCode)context.Response.StatusCode);

            var errorResponse = new ApiResult(false, GetDefaultMessageForStatusCode(context.Response.StatusCode), false, exception?.Message);

            _logger.LogError(exception, "An error occurred: {Message}", errorResponse.Message);

            await context.Response.WriteAsync(errorResponse.ToJson());
        }

        private ApiResultStatusCode GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => ApiResultStatusCode.BadRequest,
                401 => ApiResultStatusCode.UnAuthorized,
                403 => ApiResultStatusCode.Forbidden,
                404 => ApiResultStatusCode.NotFound,
                500 => ApiResultStatusCode.ServerError,
                _ => ApiResultStatusCode.ServerError
            };
        }
    }
}