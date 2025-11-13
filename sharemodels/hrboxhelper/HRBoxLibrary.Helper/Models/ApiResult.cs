using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace HRBoxLibrary.Helper.Models
{

    /// <summary>
    /// 
    /// </summary>
    /// 
    [Serializable]
    public class ApiResult
    {
        private readonly IConfiguration? _configuration;

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("IsCached")]
        public bool IsCached { get; set; }
        // public bool 

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("StatusCode")]
        public ApiResultStatusCode StatusCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [JsonProperty("Message")]
        public string? Message { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [JsonProperty("MessageCode")]
        public string? MessageCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="statusCode"></param>
        /// <param name="message"></param>
        /// <param name="isCached"></param>
        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, bool isCached = false, string? message = null, IConfiguration? configuration = null, IHeaderDictionary? headers = null , string? messageCode = null)
        {
            _configuration = configuration;
            IsSuccess = isSuccess;
            StatusCode = statusCode;
            Message = message ?? statusCode.ToDisplay();
            IsCached = isCached;
            MessageCode = messageCode;
        }

        #region Implicit Operators

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult(OkResult result)
        {
            return new ApiResult(true, ApiResultStatusCode.Success);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult(BadRequestResult result)
        {
            return new ApiResult(false, ApiResultStatusCode.BadRequest);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult(BadRequestObjectResult result)
        {
            var message = result.Value.ToString();
            if (result.Value is SerializableError errors)
            {
                var errorMessages = errors.SelectMany(p => (string[])p.Value).Distinct();
                message = string.Join(" | ", errorMessages);
            }

            return new ApiResult(false, ApiResultStatusCode.BadRequest, message: message);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult(ContentResult result)
        {
            return new ApiResult(true, ApiResultStatusCode.Success, message: result.Content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult(NotFoundResult result)
        {
            return new ApiResult(false, ApiResultStatusCode.NotFound);
        }

        #endregion


        private string GetResultMessage(string Code, ApiResultStatusCode statusCode, IHeaderDictionary? headers)
        {
            if (_configuration != null)
            {
                string CustomeMessageUri = _configuration["CustomeMessageServiceSettings:AppUrl"];
                string url = "api/v1/CustomeMessage/Get/" + Code;

                var result = (ApiTools.RestService.Get<ApiResult<string>>(CustomeMessageUri, url, headers)).Result;
                if (!result.IsSuccess)
                    return Code ?? statusCode.ToDisplay();
                else
                {
                    if (string.IsNullOrWhiteSpace(result.Data))
                        return Code ?? statusCode.ToDisplay();
                    else
                        return result.Data;
                }
            }
            else
                return Code ?? statusCode.ToDisplay();
        }
    }


    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class ApiResult<TData> : ApiResult
        where TData : class
    {
        /// <summary>
        /// 
        /// </summary>
        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public TData Data { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="statusCode"></param>
        /// <param name="data"></param>
        /// <param name="message"></param>
        /// <param name="isCached"></param>
        public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, TData data, bool isCached = false,
            string? message = null, IConfiguration? configuration = null, IHeaderDictionary? headers = null, string? messageCode = null)
            : base(isSuccess, statusCode, isCached, message, configuration, headers,messageCode)
        {
            Data = data;
            // if (Data != null)
            // {
            //     
            // }
            // bool isIList = typeof(System.Collections.IList).IsAssignableFrom(Data.GetType());
            // if (isIList)
            // {
            //     TotalCount = (Data as IList)?.Count;
            //     
            // }
        }

        #region Implicit Operators

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(TData data)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(OkResult result)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(OkObjectResult result)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, (TData)result.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(BadRequestResult result)
        {
            return new ApiResult<TData>(false, ApiResultStatusCode.BadRequest, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(BadRequestObjectResult result)
        {
            var message = result.Value.ToString();
            if (result.Value is SerializableError errors)
            {
                var errorMessages = errors.SelectMany(p => (string[])p.Value).Distinct();
                message = string.Join(" | ", errorMessages);
            }

            return new ApiResult<TData>(false, ApiResultStatusCode.BadRequest, null, message: message);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(ContentResult result)
        {
            return new ApiResult<TData>(true, ApiResultStatusCode.Success, null, message: result.Content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(NotFoundResult result)
        {
            return new ApiResult<TData>(false, ApiResultStatusCode.NotFound, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static implicit operator ApiResult<TData>(NotFoundObjectResult result)
        {
            return new ApiResult<TData>(false, ApiResultStatusCode.NotFound, (TData)result.Value);
        }

        #endregion
    }



}
