
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLGroupUpdateInputVM
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public EnvType Type { get; set; }

    public string UserName { get; set; } = null!;

    public Guid? FileId { get; set; }
    public bool NotificationStatus { get; set; }
    public bool Pined { get; set; }


}
