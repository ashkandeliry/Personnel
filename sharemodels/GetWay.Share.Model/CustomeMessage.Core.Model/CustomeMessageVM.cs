using HRBoxLibrary.Helper.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomeMessage.Core.Model
{
    public class CustomeMessageListVM
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public string? Code { get; set; }
    }
    
    public class CreateCustomeMessageVM
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public int? OrgId { get; set; }
    }


    public class CustomeMessageVM
    {
        public Guid Id { get; set; }

        public int? OrgId { get; set; }

        public string Code { get; set; } = null!;

        public string? Message { get; set; } = null!;
    }

    public class UpdateCustomeMessageVM
    {
        public Guid Id { get; set; }
        public string Message { get; set; } = null!;
        public int? OrgId { get; set; }
    }

}
