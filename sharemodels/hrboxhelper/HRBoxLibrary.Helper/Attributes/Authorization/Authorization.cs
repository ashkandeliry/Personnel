using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace HRBoxLibrary.Helper.Attributes
{
    public class Authorization : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var actionAtttr = context.ActionDescriptor as ControllerActionDescriptor;
            if (actionAtttr != null)
            {
                if (!IsProcessorRequest(context))
                {
                    var checAction = AuthorizeAction(actionAtttr);
                    if (checAction)
                    {
                        string url = "api/v1/Sso/Authorize";    //TODO set GetWay Address
                        var _configuration = context.HttpContext.RequestServices.GetService<Microsoft.Extensions.Configuration.IConfiguration>();
                        string _apiBasicUri = _configuration["AthenticationServiceSettings:AuthHost"];
                        if (string.IsNullOrWhiteSpace(_apiBasicUri))
                        {
                            context.Result = new ObjectResult(new { Message = "آدرس api احراز هویت وارد نشده است", Code = (int)HttpStatusCode.BadRequest })
                            {
                                StatusCode = (int)HttpStatusCode.BadRequest
                            };
                            return;
                        }

                        var result = await ApiTools.RestService.Get<BoolResult>(_apiBasicUri, url, context.HttpContext.Request.Headers);
                        if (result != null)
                        {
                            if (!result.Data)
                            {
                                context.Result = new ObjectResult(new { Message = result.Message, Code = (int)HttpStatusCode.Unauthorized })
                                {
                                    StatusCode = (int)HttpStatusCode.Unauthorized
                                };
                                return;
                            }
                        }
                        else
                        {
                            context.Result = new ObjectResult(new { Message = "Error On Authorized", Code = (int)HttpStatusCode.Unauthorized })
                            {
                                StatusCode = (int)HttpStatusCode.Unauthorized
                            };
                            return;
                        }
                    }
                }
            }
        }

        private bool AuthorizeAction(ControllerActionDescriptor controllerActionDescriptor)
        {
            if (controllerActionDescriptor != null)
            {
                if (controllerActionDescriptor.ControllerTypeInfo.CustomAttributes.Any(w => w.AttributeType.Name.Contains("AllowAnonymous")))
                    return false;

                if (controllerActionDescriptor.MethodInfo.CustomAttributes.Any(w => w.AttributeType.Name.Contains("AllowAnonymous")))
                    return false;
            }

            return true;
        }
        private bool IsProcessorRequest(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Request.Headers.Any(h => h.Key == "ProcessorRequest"))
                return false;
            return true;
        }
    }
}
