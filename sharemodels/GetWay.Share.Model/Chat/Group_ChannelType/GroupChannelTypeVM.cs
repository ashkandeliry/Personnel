using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model
{
    public class CreateGroupChannelTypeVM
    {
        public Guid Id { get; set; }
        public Guid EnvId { get; set; }
        public int? OrganId { get; set; } = null;
        public bool Removed { get; set; } = false;
        public Guid? PinnedMessageId { get; set; } = null;
    }

    public class EditGroupChannelTypeVM
    {
        public bool Removed { get; set; } = false;
        public Guid? PinnedMessageId { get; set; } = null;
    }
}
