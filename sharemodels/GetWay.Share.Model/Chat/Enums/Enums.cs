using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model.Enums
{

        public enum EnvType : byte
        {
            user = 1,
            Group = 2,
            Channel = 3
        }
        public enum AccessLevels : byte
        {
            Owner = 1,
            Admin = 2,
            User = 3,
        }
        public enum FileTypes
        {

        }

}
