using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Messaging.Core.Model.Env;

namespace Messaging.Core.Model
{
    public class EditEntityVM
    {
        public AttachmentVM Attachment { get; set; }
        public EditEnvirnomentVM Env { get; set; }
        public EditUserEnvTypeVM UserEnvInfo { get; set; }
        public EditGroupChannelTypeVM GroupEnvInfo { get; set; }
    }
}
