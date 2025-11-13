using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper.Core.Model
{
    public class ApplicationDTO
    {
        [JsonProperty("Id")]
        public Guid Id { get; set; }
        [JsonProperty("Name")]
        public string Name { get; set; }
        [JsonProperty("HostAddress")]
        public string HostAddress { get; set; }
    }
}
