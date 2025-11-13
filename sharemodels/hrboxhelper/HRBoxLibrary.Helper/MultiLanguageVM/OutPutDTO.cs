
using HRBoxLibrary.Helper.Enum;
using Newtonsoft.Json;

namespace HRBoxLibrary.Helper.Models
{
    public class OutPutDTO
    {
        [JsonProperty("language")]
        public Language language { get; set; }
        [JsonProperty("data")]
        public string data { get; set; }
    }
}
