using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLGroupMemberUpdateInputVM
{
    public int RoleId { get; set; }

    public long GroupId { get; set; }

    public int Id { get; set; }
}

public class HubEditMessageVM
{
    public TBLMessageUpdateInputVM Message { get; set; }

    public long GroupId { get; set; }
}

