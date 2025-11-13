using HRBoxLibrary.Helper.Enum;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;

namespace HRBoxLibrary.Helper.Extensions
{
    public static class ClaimExtensions
    {
        public static string GetId(this ClaimsPrincipal user) { return user?.Claims?.FirstOrDefault(c => c.Type.Equals(ClaimTypes.NameIdentifier, StringComparison.OrdinalIgnoreCase))?.Value; }
        public static string? GetClaimeByType(string token, ClaimToken claimToken)
        {
            if (string.IsNullOrWhiteSpace(token) || claimToken == null)
            {
                return null;
            }
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var claimValue = jwt.Claims.FirstOrDefault(c => c.Type == claimToken.ToString())?.Value;
            return claimValue;
        }
    }
}
