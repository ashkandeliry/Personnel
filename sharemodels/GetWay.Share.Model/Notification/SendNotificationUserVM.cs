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
    public class SendNotificationUserVM
    {
        public required string TypeKey { get; set; } = null!;
        public required int UserId { get; set; }
        public required int OrganizationId { get; set; }
        public required Dictionary<string, string> KeyValues { get; set; }
        public Language language { get; set; }
    }
}
