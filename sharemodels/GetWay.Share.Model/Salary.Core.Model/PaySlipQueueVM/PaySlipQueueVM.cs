using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class PaySlipQueueVMCreate
    {
        public List<PaySlipQueueVM> personels { get; set; }
    }

    public class GetPagedListPaySlipQueueVM
    {
    }

    public class PaySlipQueueVM
    {
        public long UserId { get; set; }
    }


    public class PaySlipQueueListVM
    {
        public long UserId { get; set; }
    }

}
