using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLMessageSavedOuputDTO
{
    public long Id { get; set; }

    public long UserId { get; set; }
    public DateTime CreationDate { get; set; }
    public TBLMessageOuputDTO MessageData { get; set; }

}
