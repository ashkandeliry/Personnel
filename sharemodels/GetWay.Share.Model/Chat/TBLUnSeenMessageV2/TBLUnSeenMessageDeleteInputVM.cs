using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLUnseenMessageDeleteInputVM
{
    public List<long> MessageIds { get; set; }
    public long UserId { get; set; }
}

public class ChangeStateToSeenVM
{
    public long UserId { get; set; }
    public long MessageId { get; set; }
}
