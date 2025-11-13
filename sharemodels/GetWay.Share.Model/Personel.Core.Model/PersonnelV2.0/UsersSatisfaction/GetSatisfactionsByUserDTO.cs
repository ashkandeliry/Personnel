using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GetWay.Core.Model.Enums;

namespace PersonelManagement.Core.Model
{
    public class GetSatisfactionsByUserDTO
    {
        [JsonProperty("FirstName")]
        public string FirstName { get; set; }
        [JsonProperty("LastName")]
        public string LastName { get; set; }
        [JsonProperty("DisplayName")]
        public string DisplayName { get; set; }

        [JsonProperty("Lvl")]
        public SatisfactionsType Lvl { get; set; }
    }
}
