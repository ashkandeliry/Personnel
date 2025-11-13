using Newtonsoft.Json;

namespace GeneralSetting.Core.Model;

public class GeneralSettingKeyUpdateInputVM
{
    [JsonProperty("KeyName")]
    public string KeyName { get; set; } = null!;
}
