using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model.Models
{
    public class UserOtpCode
    {
        public UserOtpCode()
        {

        }
        public string OtpCode { get; set; }
        public DateTime ExpireTime { get; set; }
        public int UseCount { get; set; }
        public Guid OtpGuid { get; set; }
    }
}
