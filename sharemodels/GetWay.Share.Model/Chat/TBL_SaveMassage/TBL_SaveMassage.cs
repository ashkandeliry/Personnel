using Messaging.Core.Model.TBL_Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model
{
    public class CreacteTBL_SaveMassageVM
    {
        public Guid MessageId { get; set; }
        public int UserOrgId { get; set; }
    }
    public class UpdateTBL_SaveMassageVM
    {
        public Guid Id { get; set; }
        public Guid MessageId { get; set; }
        public int UserOrgId { get; set; }
    }
    public class GetTBL_SaveMassageVM
    {
        public Guid Id { get; set; }
    }
    
    public class GetTBL_SaveMassageDTO
    {
        public Guid Id { get; set; }
        public Guid MessageId { get; set; }
        public string Message { get; set; }
        public int UserOrgId { get; set; }
        public string MessageTime { get; set; }
    }
    public class GetListTBL_SaveMassageDTO
    {
        public Guid Id { get; set; }
        public GetUserChatMessageDTO Message { get; set; }
        public int UserOrgId { get; set; }
    }

    public class ListTBL_SaveMassageVM
    {
        public int UserOrgId { get; set; }
        public int? page_size { get; set; }
        public int? page_index { get; set; }
    }
}
