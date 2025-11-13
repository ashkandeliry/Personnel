using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GetWay.Share.Model.Enums;

namespace Messaging.Core.Model
{
    public class GropsModifiersAddVM
    {
        public Guid EnvironmentId { get; set; }
        public Guid AccesslvlId { get; set; }
    }
    
    public class GropsModifiersGetVM
    {
        public Guid EnvironmentId { get; set; }
        public long UserId { get; set; }
        public AccessLevels AccessLvl { get; set; }
    }

}
