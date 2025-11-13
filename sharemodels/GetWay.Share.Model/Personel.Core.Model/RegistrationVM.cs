using GetWay.Share.Model.Enums;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using static GetWay.Core.Model.Enums;

namespace GetWay.Core.Model
{
    public class CreateRegistration
    {
        public RegistrationType registrationType { get; set; }
        [MinLength(5)]
        public string? CompanyName { get; set; }
        [MinLength(3)]
        public required string FirstName { get; set; }
        [MinLength(3)]
        public required string LastName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [StringLength(10)]
        public required string NationalCode { get; set; }
        [StringLength(11)]
        public required string Mobile { get; set; }
        [MinLength(8)]
        public required string Password { get; set; }
        [MinLength(8)]
        public required string Repassword { get; set; }
        public int IntroductionType { get; set; }
        public string? AppHash { get; set; }

    }
    public class RegisterByOTPVM
    {
        [JsonProperty("NationalCode")]
        public required string NationalCode { get; set; }
        [JsonProperty("OtpCode")]
        public required string OtpCode { get; set; }
    }
}
