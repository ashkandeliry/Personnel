using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Messaging.Core.Model.Env;

namespace Messaging.Core.Model
{
    public class CreateNewEntityVm
    {
        public CreateEnvirnomentVM Env { get; set; }
        public CreateUserEnvTypeVM UserEnvInfo { get; set; }
        public CreateGroupChannelTypeVM GroupEnvInfo { get; set; }
        public AttachmentVM attachment { get; set; }
    }
}
