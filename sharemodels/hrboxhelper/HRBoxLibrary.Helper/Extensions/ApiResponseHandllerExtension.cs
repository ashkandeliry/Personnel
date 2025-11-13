using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace HRBoxLibrary.Helper.Extensions
{
    public static class ApiResponseHandllerExtension
    {
        public static async Task<string?> ApiResponseHandller(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return content;
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException($"API call failed with status {(int)response.StatusCode}: {content}");
            else if (response.StatusCode == HttpStatusCode.NotFound)
                throw new KeyNotFoundException($"API call failed with status {(int)response.StatusCode}: {content}");
            else if (response.StatusCode == HttpStatusCode.BadRequest)
                throw new ArgumentException($"API call failed with status {(int)response.StatusCode}: {content}");
            else
                throw new Exception($"API call failed with status {(int)response.StatusCode}: {content}");
        }
    }
}
