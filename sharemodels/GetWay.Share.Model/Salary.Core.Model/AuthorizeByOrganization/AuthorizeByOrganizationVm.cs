using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class AuthorizeByOrganizationDto
    {
        public int PositionId { get; set; }
        public int OrganId { get; set; }
        public int UserId { get; set; }
    }
}
