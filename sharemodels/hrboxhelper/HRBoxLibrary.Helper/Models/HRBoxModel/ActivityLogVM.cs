using Newtonsoft.Json;

namespace HRBoxLibrary.Helper.Models
{
    public class ActivityLogVM
    {
        [JsonProperty("ApplicationId")]
        public Guid ApplicationId { get; set; }
        [JsonProperty("TableName")]
        public string TableName { get; set; } = null!;
        [JsonProperty("Action")]
        public byte Action { get; set; }
        [JsonProperty("ServiceName")]
        public string ServiceName { get; set; } = null!;
        [JsonProperty("UserId")]
        public long UserId { get; set; }
        [JsonProperty("OrganizationId")]
        public int? OrganizationId { get; set; }
        [JsonProperty("PositionId")]
        public int? PositionId { get; set; }
        [JsonProperty("NewValue")]
        public string? NewValue { get; set; }
        [JsonProperty("OldValue")]
        public string? OldValue { get; set; }
    }
}
