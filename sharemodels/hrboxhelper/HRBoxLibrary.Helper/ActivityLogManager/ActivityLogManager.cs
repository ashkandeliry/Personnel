using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper
{
    public class ActivityLogManager
    {
        private readonly string _endPoint;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRequestInfo _requestInfo;
        public ActivityLogManager(string endPoint, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IRequestInfo requestInfo)
        {
            _endPoint = endPoint;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _requestInfo = requestInfo;
        }
        public async Task Add(string EntityName , string JsonValue)
        {
            try
            {
                string hostUrl = _configuration["GetWayServiceSettings:AppUrl"];

                ApiAction apiAction = ApiAction.Unknown;
                if (_httpContextAccessor.HttpContext.Request.Method == "POST")
                    apiAction = ApiAction.POST;
                if (_httpContextAccessor.HttpContext.Request.Method == "GET")
                    apiAction = ApiAction.GET;
                string serviceName = _httpContextAccessor.HttpContext.Request.Path;
                Guid applicationId = Guid.Empty;
                string appId = _configuration["CoreSiteSettings:ApplicationId"];
                if (!string.IsNullOrWhiteSpace(appId))
                    applicationId = Guid.Parse(appId);

                ActivityLogVM model = new ActivityLogVM
                {
                    Action = (byte)apiAction,
                    ApplicationId = applicationId,
                    OrganizationId = _requestInfo.OrganizationId,
                    PositionId = _requestInfo.PositionId,
                    UserId = _requestInfo.UserId,
                    TableName = EntityName,
                    ServiceName = serviceName,
                    NewValue = JsonValue
                };
                string contentValue = JsonConvert.SerializeObject(model);
                var res = await ApiTools.RestService.Post(hostUrl, _endPoint, contentValue, _httpContextAccessor.HttpContext.Request.Headers);
                var finalResult = JsonConvert.DeserializeObject<ApiResult<BoolResult>>(res);
            }
            catch (Exception ex)
            {
            }
        }
    }
}
