using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class PagedListSkillResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int? ParentSkillId { get; set; }
        public byte Level { get; set; }
    }
}
