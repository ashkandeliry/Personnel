using Newtonsoft.Json;

namespace GeneralSetting.Core.Model;

public class GeneralSettingKeyGetInputVM
{
    [JsonProperty("Id")]
    public int Id { get; set; }

    [JsonProperty("KeyName")]
    public string KeyName { get; set; } = null!;
}
