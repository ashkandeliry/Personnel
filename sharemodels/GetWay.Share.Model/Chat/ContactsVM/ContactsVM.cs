using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using GetWay.Share.Model.Enums;
using GetWay.Core.Model;

namespace Messaging.Core.Model
{
    public class UserContactDTO
    {
        public long UserID { get; set; }
        public string FullName { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? UserName { get; set; }
    }
    
    public class UserContactByUserNameDTO
    {
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string? Image { get; set; }
    }
    
    public class UserContactSearchVM
    {
        public string? Name { get; set; }
    }

    public class UserInfoDTO
    {
        public string FullName { get; set; }
        public long UserID { get; set; }
        //public AccessLevels Role { get; set; }
        //public string RoleTitle { get; set; }

    }

}
