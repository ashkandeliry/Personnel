using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Chat
{
    public class TBLMessageListFilterByGroupIdVM
    {
        public int? page_size { get; set; }
        public int? page_index { get; set; }
        public long? GroupId { get; set; }
        public string? Search { get; set; }
    }
}
