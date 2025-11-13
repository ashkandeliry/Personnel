
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace Massaging.Core.Model
{
    public class TBLAttachmentListFilterVM
    {
        public int? page_size { get; set; }
        public int? page_index { get; set; }
        public Guid FileId { get; set; }
    }
}
