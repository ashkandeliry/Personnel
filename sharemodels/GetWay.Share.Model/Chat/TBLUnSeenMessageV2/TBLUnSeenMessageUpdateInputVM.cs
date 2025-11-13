using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLUnseenMessageUpdateInputVM
{
    public long Id { get; set; }

    public long MessageId { get; set; }

    public long UserId { get; set; }

}
