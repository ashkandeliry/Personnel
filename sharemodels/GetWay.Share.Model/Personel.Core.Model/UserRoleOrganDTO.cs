using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class UserRoleOrganOutputDTO
    {
        [JsonProperty("UserId")]
        public long UserId { get; set; }
        [JsonProperty("RoleId")]
        public int? RoleId { get; set; }
        [JsonProperty("OrgId")]
        public int OrgId { get; set; }
    }
    
    public class UserRoleOrganInPutDTO
    {
        [JsonProperty("Page_Index")]
        public int? Page_Index { get; set; }
        [JsonProperty("Page_Size")]
        public int? Page_Size { get; set; }
    }
}
