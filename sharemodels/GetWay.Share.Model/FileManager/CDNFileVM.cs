
using GetWay.Share.Model.Enums;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.FileManager
{
    public class CreateAttachmentVM
    {
        [JsonProperty("File")]
        public IFormFile? File { get; set; }
        [JsonProperty("AssetType")]
        public AssetTypeEnum AssetType { get; set; }
    }
}
