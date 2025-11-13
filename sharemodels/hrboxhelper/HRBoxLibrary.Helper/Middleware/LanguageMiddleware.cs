
using HRBoxLibrary.Helper.Enum;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace HRBoxLibrary.Helper.Middleware
{
    public class LanguageMiddleware
    {
        private readonly RequestDelegate _next;

        public LanguageMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            int lang = ((int)Language.Persian);
            if (httpContext.Request.Headers.TryGetValue("Language", out var headerValue))
            {
                if (int.TryParse(headerValue, out lang) == false)
                {
                    lang = ((int)Language.Unknown);
                }
            }
            else if (httpContext.Request.Cookies.TryGetValue("Language", out var cookieValue))
            {
                if (int.TryParse(cookieValue, out lang) == false)
                {
                    lang = ((int)Language.Unknown);
                }
            }
            else if (httpContext.Request.Query.TryGetValue("Language", out var queryValue))
            {
                if (int.TryParse(queryValue, out lang) == false)
                {
                    lang = ((int)Language.Unknown);
                }
            }
            try
            {
                httpContext.Items["Language"] = (Language)lang;
            }
            catch (Exception)
            {
                httpContext.Items["Language"] = ((int)Language.Unknown);
            }
            await _next(httpContext);
        }
    }

    public static class LanguageMiddlewareExtensions
    {
        public static IApplicationBuilder UseLanguageMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LanguageMiddleware>();
        }
    }
}
