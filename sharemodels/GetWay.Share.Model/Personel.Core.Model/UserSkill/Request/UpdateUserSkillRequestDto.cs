using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class UpdateUserSkillRequestDto
    {
        public int UserId { get; set; }
        public int SkillId { get; set; }
    }
}
