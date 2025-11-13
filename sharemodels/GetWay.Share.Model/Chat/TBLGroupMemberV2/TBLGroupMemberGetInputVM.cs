using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLGroupMemberGetInputVM
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public AccessLevels RoleId { get; set; }

    public Guid GroupId { get; set; }


}
