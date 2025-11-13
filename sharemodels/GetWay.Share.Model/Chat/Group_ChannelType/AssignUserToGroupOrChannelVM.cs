using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model
{
    public class AssignUserToGroupOrChannelVM
    {
        public Guid UserEnvId { get; set; }
        public Guid GroupEnvId { get; set; }
    }
}
