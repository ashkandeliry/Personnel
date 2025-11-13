using Messaging.Core.Model;
using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLGroupMemberOuputDTO
{
    public int Id { get; set; }

    public AccessLevels RoleId { get; set; }

    public long GroupId { get; set; }

    public UserContactDTO UserInfo { get; set; }

}
