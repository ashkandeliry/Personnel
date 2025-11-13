using Newtonsoft.Json;

namespace HRBoxLibrary.Helper.Models
{
    public class TokenDetailDto
    {
        [JsonProperty("UserId")]
        public int UserId { get; set; }
        [JsonProperty("PositionId")]
        public int? PositionId { get; set; }
        [JsonProperty("OrganizationId")]
        public int? OrganizationId { get; set; }
    }
}
