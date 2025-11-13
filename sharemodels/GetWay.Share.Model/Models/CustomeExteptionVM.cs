using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model
{
    public class CustomeExteption: Exception
    {
        public string? Code { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
