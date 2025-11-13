using HRBoxLibrary.Helper.ApiTools;
using HRBoxLibrary.Helper.Core.Model;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace HRBoxLibrary.Helper
{
    public static class UiRequestManagment
    {
        public static async Task<string> RequestManager(IHttpContextAccessor _httpContextAccessor, IConfiguration _configuration, string? contentValue = null)
        {
            try
            {
                string GetWayHostUrl = _configuration["GetWayServiceSettings:AppUrl"];

                string hostUrl = _httpContextAccessor.HttpContext.Request.Headers["HostUrl"];
                if (string.IsNullOrWhiteSpace(hostUrl))
                    throw new Exception("host Address not set on headers");
                
                string actionUrl = _httpContextAccessor.HttpContext.Request.Headers["ActionUrl"];
                if (string.IsNullOrWhiteSpace(actionUrl))
                    throw new Exception("host Address not set on headers");

                string ApiRes = string.Empty;
                
                string url = "api/v1/Application/GetByBaseUrl/" + hostUrl;
                ApiResult<ApplicationDTO> MainHostUrl = await RestService.Get<ApiResult<ApplicationDTO>>(GetWayHostUrl, url, _httpContextAccessor.HttpContext.Request.Headers);

                if (_httpContextAccessor.HttpContext.Request.Method.ToLower() == "get")
                {
                    ApiRes = await RestService.GetApiJson(MainHostUrl.Data.HostAddress, actionUrl , _httpContextAccessor.HttpContext.Request.Headers);
                }
                else if (_httpContextAccessor.HttpContext.Request.Method.ToLower() == "post")
                {
                    if (string.IsNullOrWhiteSpace(contentValue))
                        throw new Exception("request content data con not be null");

                    ApiRes = await RestService.Post(MainHostUrl.Data.HostAddress, actionUrl, contentValue, _httpContextAccessor.HttpContext.Request.Headers);
                }
                else
                    throw new Exception("Suported rest api type : GET , POST");

                return ApiRes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

    }
}
