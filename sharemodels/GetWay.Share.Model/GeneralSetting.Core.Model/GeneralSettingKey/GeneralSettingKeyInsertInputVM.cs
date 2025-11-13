using Newtonsoft.Json;

namespace GeneralSetting.Core.Model;

public class GeneralSettingKeyInsertInputVM
{
    [JsonProperty("KeyName")]
    public string KeyName { get; set; } = null!;
}
