using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model
{
    public class UsersHealthCheckOutputDTO
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? Title { get; set; }
        public int? Amount { get; set; }
        public bool? DoesItRequireTreatment { get; set; }
        public Guid? AttachedFile { get; set; }
        //public DateTime? CreatedOnDate { get; set; }
        //public long CreatedByUserId { get; set; }
        //public long? LastModifiedByUserId { get; set; }
        //public DateTime? LastModifiedOnDate { get; set; }
        //public DateTime? DeletedOnDate { get; set; }
        //public long? DeletedByUserId { get; set; }
        //public byte RecordStatus { get; set; }

        public bool IsDelete { get; set; }

    }
}
