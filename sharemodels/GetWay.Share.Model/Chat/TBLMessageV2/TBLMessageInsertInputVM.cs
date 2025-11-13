
using Microsoft.AspNetCore.Http;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLMessageInsertInputVM
{
    public string? Text { get; set; }

    public long? ParrentId { get; set; }

    /// <summary>
    /// Group - Channel - User
    /// </summary>
    public EnvType EnvType { get; set; }

    //public long? OrganizationId { get; set; }

    //public long? PositionId { get; set; }

    //public long? UserId { get; set; }

    public bool? Forwared { get; set; }

    public bool? Replied { get; set; }

    public bool Pined { get; set; }

    public Guid? FileId { get; set; }
}

public class HubSendMessageVM
{
    public TBLMessageInsertInputVM Message { get; set; }
    public long GroupId { get; set; }
}