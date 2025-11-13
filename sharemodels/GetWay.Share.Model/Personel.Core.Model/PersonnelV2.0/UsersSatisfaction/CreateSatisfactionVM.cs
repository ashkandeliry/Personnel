using Newtonsoft.Json;
using static GetWay.Core.Model.Enums;

namespace PersonelManagement.Core.Model
{
    public class CreateSatisfactionVM
    {
        [JsonProperty("UserId")]
        public int UserId { get; set; }

        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }

        [JsonProperty("Type")]
        public SatisfactionsType Type { get; set; }
    }
}
