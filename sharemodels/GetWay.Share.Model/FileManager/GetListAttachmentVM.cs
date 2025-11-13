using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.FileManager
{
    public class GetListAttachmentVM
    {
        public GetListAttachmentVM()
        {
            Ids = new List<Guid>();
        }
        public List<Guid> Ids { get; set; }
    }
    public class GetAttachmentVM
    {
        public Guid Id { get; set; }
        public string Path { get; set; }
        public string? Extentions { get; set; }
        public string? Fullurl { get; set; }
    }
}
