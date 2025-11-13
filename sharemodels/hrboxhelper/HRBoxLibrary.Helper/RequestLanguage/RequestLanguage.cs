using HRBoxLibrary.Helper.Enum;
using Microsoft.AspNetCore.Http;

namespace HRBoxLibrary.Helper
{
    public class RequestLanguage : IRequestLanguage
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public RequestLanguage(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public Language Language
        {
            get
            {
                string lang = _httpContextAccessor.HttpContext.Request.Headers["Language"].ToString();
                if (!string.IsNullOrWhiteSpace(lang))
                    return (Language)(byte.Parse(lang));
                else
                    return Language.Unknown;
            }
        }

    }

}
