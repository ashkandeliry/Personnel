using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLMessageSavedGetInputVM
{
    public Guid Id { get; set; }

    public long UserId { get; set; }

    public Guid MessageId { get; set; }

    public DateTime CreationDate { get; set; }

}
