
using HRBoxLibrary.Helper.Enum;
using Newtonsoft.Json;
namespace HRBoxLibrary.Helper.Models
{
    public class MultiLanguageVM
    {
        [JsonProperty("language")]
        public Language language { get; set; }
    }
}
