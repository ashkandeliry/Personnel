using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class GetSatisfactionsDTO
    {
        [JsonProperty("Date")]
        public DateTime Date { get; set; }
        [JsonProperty("Lvl1Count")]
        public int Lvl1Count { get; set; }
        [JsonProperty("Lvl2Count")]
        public int Lvl2Count { get; set; }
        [JsonProperty("Lvl3Count")]
        public int Lvl3Count { get; set; }
        [JsonProperty("Lvl4Count")]
        public int Lvl4Count { get; set; }

    }
}
