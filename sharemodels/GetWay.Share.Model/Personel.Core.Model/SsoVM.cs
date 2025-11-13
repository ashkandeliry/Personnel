using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    //public class TokenDetailDto
    //{
    //    public long UserId { get; set; }
    //    public int? OrgId { get; set; }
    //    public int? RoleId { get; set; }
    //}
    public class GetTokenByOrganizationDTO
    {
        [JsonProperty("UserPositions")]
        public List<PositionDtoForSSO> UserPositions { get; set; } = new List<PositionDtoForSSO>();
        [JsonProperty("Token")]
        public string Token { get; set; }
    }
    public class GetTokenByUserNameDTO
    {
        [JsonProperty("Token")]
        public string Token { get; set; }
        [JsonProperty("Organnizations")]
        public List<OrganizarionForUserOrgsDto> Organnizations { get; set; } = new List<OrganizarionForUserOrgsDto>();
    }
    public class GetTokenByUserNameVM
    {
        [JsonProperty("UserName")]
        public string UserName { get; set; }
        [JsonProperty("Password")]
        public string Password { get; set; }
    }

    public class TokenListDto
    {
        [JsonProperty("CreationDate")]
        public string CreationDate { get; set; }
        [JsonProperty("ExpireDate")]
        public string ExpireDate { get; set; }
        [JsonProperty("UserId")]
        public long UserId { get; set; }
        [JsonProperty("IsExpired")]
        public bool IsExpired { get; set; }
    }
    public class RefreshTokenVM
    {
        [JsonProperty("PositionId")]
        public string PositionId { get; set; }
        [JsonProperty("OrgId")]
        public string OrgId { get; set; }
        [JsonProperty("UserId")]
        public string UserId { get; set; }
    }

    public class TokenListVM
    {
        [JsonProperty("Page_Index")]
        public int? Page_Index { get; set; }
        [JsonProperty("Page_Size")]
        public int? Page_Size { get; set; }

        [JsonProperty("UserID")]
        public long UserID { get; set; }
    }
    public class SendOTPVM
    {
        [JsonProperty("UsernameOrMobile")]
        public required string UsernameOrMobile { get; set; }
        [JsonProperty("AppHash")]
        public string AppHash { get; set; }
    }
    public class LoginByOTPVM
    {
        [JsonProperty("UsernameOrMobile")]
        public required string UsernameOrMobile { get; set; }
        [JsonProperty("OtpCode")]
        public string OtpCode { get; set; }
    }
    public class ResetPasswoedByOTPVM
    {
        [JsonProperty("UsernameOrMobile")]
        public string UsernameOrMobile { get; set; }
        [JsonProperty("GuidCode")]
        public string GuidCode { get; set; }
        [JsonProperty("NewPassword")]
        public string NewPassword { get; set; }
        [JsonProperty("NewPasswordRepeat")]
        public string NewPasswordRepeat { get; set; }
    }
    public class ResetPasswoedCheckOTP
    {
        [JsonProperty("UsernameOrMobile")]
        public string UsernameOrMobile { get; set; }
        [JsonProperty("OtpCode")]
        public string OtpCode { get; set; }
    }
}
