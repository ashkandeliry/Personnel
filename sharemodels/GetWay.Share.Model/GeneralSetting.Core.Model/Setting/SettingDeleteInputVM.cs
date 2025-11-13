using GetWay.Share.Model.Enums;
using Newtonsoft.Json;

namespace GeneralSetting.Core.Model;

public class SettingDeleteInputVM
{
    [JsonProperty("Id")]
    public int Id { get; set; }
    [JsonProperty("CreationDate")]
    public DateTime CreationDate { get; set; }
    [JsonProperty("CreatedByUserId")]
    public long CreatedByUserId { get; set; }
    [JsonProperty("LastModifiedByUserId")]
    public long? LastModifiedByUserId { get; set; }
    [JsonProperty("LastModifiedOnDate")]
    public DateTime? LastModifiedOnDate { get; set; }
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
    [JsonProperty("SettingDeleteInputVMValue")]
    public string SettingDeleteInputVMValue { get; set; } = null!;
    [JsonProperty("FromDate")]
    public DateTime? FromDate { get; set; }
}
