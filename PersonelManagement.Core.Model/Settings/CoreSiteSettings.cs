namespace Service.Core.Model.Settings
{
    public class AthenticationServiceSettings
    {
        public string AuthHost { get; set; }

    }
    public class AttachmentServiceSettings
    {
        public string AppUrl { get; set; }

    }

    public class GetWayServiceSettings
    {
        public string AppUrl { get; set; }

    }
    public class DnnServiceSettings
    {
        public string? SetTokenUrl { get; set; }
        public string? ApiKey { get; set; }
    }

    public class CoreSiteSettings
    {
        public Guid ApplicationId { get; set; }
        public int OtpExpireTime { get; set; }
        public Guid DefaultSmsToken { get; set; }
        public JwtSettings Jwt { get; set; }

    }

    public class JwtSettings
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public int NotBeforeMinutes { get; set; }
        public int ExpirationMinutes { get; set; }
    }
}
