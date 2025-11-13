using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class GetOrganizationPaySlipDTO
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int OrganId { get; set; }
    }
}
