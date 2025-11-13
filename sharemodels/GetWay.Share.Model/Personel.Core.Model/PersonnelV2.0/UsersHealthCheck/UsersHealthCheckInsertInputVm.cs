using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class UsersHealthCheckInsertInputVm
    {
        //public long Id { get; set; }
        public long UserId { get; set; }
        public string? Title { get; set; }
        public int? Amount { get; set; }
        public bool? DoesItRequireTreatment { get; set; }
        public Guid? AttachedFile { get; set; }
    }
}
