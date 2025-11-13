using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Enum;

namespace GetWay.Share.Model.Notification
{
    public class SendNotificationVM
    {
        public required string TypeKey { get; set; } = null!;
        public required Guid Token { get; set; }
        public required Dictionary<string, string> KeyValues { get; set; }
        public string Email { get; set; } = null!;
        public required string Mobile { get; set; } = null!;
        public Language language { get; set; }
    }
}
