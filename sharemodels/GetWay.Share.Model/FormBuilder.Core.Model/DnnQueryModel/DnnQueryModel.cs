using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGenerator.Core.Model
{
    public class DnnQueryModelDTO
    {
        public string Text { get; set; }
        public int Value { get; set; }
    }
    
    public class DnnQueryModelVM
    {
        public string Query { get; set; }
    }

}
