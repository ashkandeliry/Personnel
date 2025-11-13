using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper
{
    public class RequestInfo : IRequestInfo
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public RequestInfo(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public int UserId
        {
            get
            {
                var result = GetValueFromToken<int>(ClaimToken.UserId);
                return result;
            }
        }

        public int OrganizationId
        {
            get
            {
                var result = GetValueFromToken<int>(ClaimToken.OrganizationId);
                return result;
            }
        }

        public int PositionId
        {
            get
            {
                var result = GetValueFromToken<int>(ClaimToken.PositionId);
                return result;
            }
        }

        public DateTime ModifyDate => DateTime.Now;
        private T? GetValueFromToken<T>(string type)
        {
            string Token = _httpContextAccessor.HttpContext.Request.Headers["AccessToken"];
            if (!string.IsNullOrWhiteSpace(Token))
            {
                var jwt = new JwtSecurityTokenHandler().ReadJwtToken(Token);
                string? claimValue = jwt.Claims.FirstOrDefault(c => c.Type == type)?.Value;
                return CastValue<T>(claimValue);
            }
            else
            {
                return default;
            }
        }
        public T? GetValueFromToken<T>(ClaimToken type)
        {
            return GetValueFromToken<T>(type.ToString());
        }
        private T? CastValue<T>(string? value)
        {
            if (value is T variable) return variable;

            try
            {
                if (value != null && value != "")
                {
                    var item = JsonConvert.SerializeObject(value);
                    return JsonConvert.DeserializeObject<T>(item);
                }

                return JsonConvert.DeserializeObject<T>(string.Empty);
            }
            catch
            {
                return default;
            }
        }

    }

}
