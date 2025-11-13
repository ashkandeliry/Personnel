using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLGroupMemberInsertInputVM
{
    public List<long> UserId { get; set; }

    public AccessLevels RoleId { get; set; }

    public long GroupId { get; set; }


}
