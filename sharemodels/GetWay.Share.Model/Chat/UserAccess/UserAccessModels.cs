using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GetWay.Share.Model.Enums;

namespace Messaging.Core.Model.UserAccess
{
    public class UserAccessCreateVM
    {
        public long UserId { get; set; }
        public AccessLevels Level { get; set; }
    }

    public class UserAccessEditVM
    {
        public Guid Id { get; set; }
        public AccessLevels Level { get; set; }
    }

    public class UserAccessGetVM
    {
        public Guid Id { get; set; }
        public AccessLevels Level { get; set; }
        public long UserId { get; set; }
    }

}
