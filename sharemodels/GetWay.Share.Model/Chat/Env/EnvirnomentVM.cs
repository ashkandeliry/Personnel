using GetWay.Share.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model.Env
{
    public class CreateEnvirnomentVM
    {
        public Guid Id { get; set; }

        public EnvType EnvType { get; set; }

        public DateTime LastActivity { get; set; } = DateTime.Now;

        public bool Notif { get; set; } = true;

        public Guid? CreatorId { get; set; } = null;

        public string UserName { get; set; }

    }

    public class EditEnvirnomentVM
    {
        public Guid Id { get; set; }

        public EnvType EnvType { get; set; }

        public DateTime LastActivity { get; set; } = DateTime.Now;

        public bool Notif { get; set; }

        public string UserName { get; set; }
    }
}
