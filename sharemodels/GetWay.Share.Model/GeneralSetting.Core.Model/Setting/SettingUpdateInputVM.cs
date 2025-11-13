using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;
using Newtonsoft.Json;

namespace GeneralSetting.Core.Model;

public class SettingUpdateInputVM
{
    [JsonProperty("ServiceId")]
    public Guid? ServiceId { get; set; }
    [JsonProperty("OrganId")]
    public int? OrganId { get; set; }
    [JsonProperty("UserId")]
    public long? UserId { get; set; }
    [JsonProperty("KeyId")]
    public int KeyId { get; set; }
    [JsonProperty("ValueType")]
    public DataType ValueType { get; set; }
    [JsonProperty("SettingValue")]
    public string SettingValue { get; set; } = null!;
    [JsonProperty("FromDate")]
    public DateTime? FromDate { get; set; }
}
