using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class CreateUserSkillRequestDto
    {
        public long UserId { get; set; }
        public long SkillId { get; set; }
    }
}
