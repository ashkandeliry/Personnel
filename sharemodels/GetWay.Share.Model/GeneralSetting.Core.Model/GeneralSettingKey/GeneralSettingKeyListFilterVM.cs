using Newtonsoft.Json;

namespace GeneralSetting.Core.Model
{
    public class GeneralSettingKeyListFilterVM
    {
        
        [JsonProperty("search_term")]
        public string? search_term { get; set; }
    }
}
