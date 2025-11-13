using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLGroupMemberDeleteInputVM
{
    public int Id { get; set; }
}

public class RmoveMessagesVM
{
    public List<long> MessageId { get; set; }
    public long GroupId { get; set; }
}

public class RemoveGroupMemberVM
{
    public long UserId{ get; set; }
    public long GroupId { get; set; }
}

