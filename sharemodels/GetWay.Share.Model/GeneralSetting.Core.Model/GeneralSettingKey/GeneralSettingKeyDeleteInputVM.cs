using Newtonsoft.Json;

namespace GeneralSetting.Core.Model;

public class GeneralSettingKeyDeleteInputVM
{
    [JsonProperty("Id")]
    public int Id { get; set; }

    [JsonProperty("KeyName")]
    public string KeyName { get; set; } = null!;
}
