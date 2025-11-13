using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class PersonListDto
    {

        public int OrganizationId { get; set; }

        public int UserId { get; set; }
        public int PositionId { get; set; }
        public string Name { get; set; }
        public string Family { get; set; }
    }
    public class PersonVM
    {
        public Guid MonthId { get; set; }
    }
}
