using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLUnseenMessageGetInputVM
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }

    public long UserId { get; set; }

}
