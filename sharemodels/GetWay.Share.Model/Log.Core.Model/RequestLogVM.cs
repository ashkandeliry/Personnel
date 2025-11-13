using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Log.Core.Model
{
    public class RequestLogVM
    {
        [JsonProperty("Exception")]
        public string Exception { get; set; }
        [JsonProperty("OrganizationId")]
        public int? OrganizationId { get; set; }
        [JsonProperty("PositionId")]
        public int? PositionId { get; set; }
        [JsonProperty("RequestIp")]
        public string? RequestIp { get; set; }
        [JsonProperty("RequestBaseAddress")]
        public string? RequestBaseAddress { get; set; }
        [JsonProperty("RequestRoute")]
        public string? RequestRoute { get; set; }
        [JsonProperty("RequestBody")]
        public string? RequestBody { get; set; }
        [JsonProperty("RequestType")]
        public string? RequestType { get; set; }
        [JsonProperty("Response")]
        public string? Response { get; set; }
        [JsonProperty("ResponseCode")]
        public int? ResponseCode { get; set; }
        [JsonProperty("ServiceId")]
        public Guid? ServiceId { get; set; }
        [JsonProperty("UserId")]
        public long? UserId { get; set; }
    }
}
