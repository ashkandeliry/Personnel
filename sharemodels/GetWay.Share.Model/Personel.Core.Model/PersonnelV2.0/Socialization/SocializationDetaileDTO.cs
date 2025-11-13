using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class SocializationDetaileDTO
    {
        public string SocializationName { get; set; }
        public List<SocializationDetaileList> Detail { get; set; }
    }

    public class SocializationDetaileList
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime SendDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Time { get; set; }
    }
}
