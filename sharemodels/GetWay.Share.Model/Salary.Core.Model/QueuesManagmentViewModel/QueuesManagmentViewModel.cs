using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class QueuesManagmentListInputDTO
    {
    }
    
    public class QueuesManagmentCreateInputDTO
    {
        public string Name { get; set; }

        public bool Status { get; set; }

        public string startHour { get; set; }
        public string startMinut { get; set; }
        public string startSecond { get; set; }
        
        public string endHour { get; set; }
        public string endMinut { get; set; }
        public string endSecond { get; set; }


        public int Interval { get; set; }
    }

    public class QueuesManagmentUpdateInputDTO
    {
        public string Name { get; set; }

        public bool Status { get; set; }

        public string startHour { get; set; }
        public string startMinut { get; set; }
        public string startSecond { get; set; }

        public string endHour { get; set; }
        public string endMinut { get; set; }
        public string endSecond { get; set; }


        public int Interval { get; set; }
    }
    
    public class QueuesManagmentOutputDTO
    {
        public string Name { get; set; }

        public bool Status { get; set; }

        public string startHour { get; set; }
        public string startMinut { get; set; }
        public string startSecond { get; set; }

        public string endHour { get; set; }
        public string endMinut { get; set; }
        public string endSecond { get; set; }


        public int Interval { get; set; }
    }


}
