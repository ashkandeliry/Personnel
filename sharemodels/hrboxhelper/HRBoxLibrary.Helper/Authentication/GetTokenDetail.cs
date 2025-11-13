using HRBoxLibrary.Helper.ApiTools;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper.Authentication
{
    public class Authentication
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public Authentication(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;

        }
        public async Task<ApiResult<TokenDetailDto>> GetTokenDetail()
        {
            try
            {
                string url = "api/v1/Sso/GetTokenDetaile";
                string _apiBasicUri = _configuration["AthenticationServiceSettings:AuthHost"];
                if (string.IsNullOrWhiteSpace(_apiBasicUri))
                    throw new Exception("آدرس سامانه احراز هویت درست وارد نشده است");

                ApiResult<TokenDetailDto> result = await RestService.Get<ApiResult<TokenDetailDto>>(_apiBasicUri, url, _httpContextAccessor.HttpContext.Request.Headers);
                if (result != null)
                {
                    if (!result.IsSuccess)
                        throw new Exception(result.Message);

                    return result;
                }
                else
                {
                    throw new Exception("احراز هویت انجام نشد");
                }
            }
            catch (Exception ex)
            {
                return new ApiResult<TokenDetailDto>(false, ApiResultStatusCode.UnAuthorized, null, isCached: true, message: ex.Message);
            }

        }
    }
}
