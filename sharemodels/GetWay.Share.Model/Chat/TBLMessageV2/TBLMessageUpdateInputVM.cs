
using Microsoft.AspNetCore.Http;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLMessageUpdateInputVM
{
    public long Id { get; set; }

    public string? Text { get; set; }

    /// <summary>
    /// Group - Channel - User
    /// </summary>
    public bool? Forwared { get; set; }

    public bool? Replied { get; set; }

    public bool Pined { get; set; }

    public Guid? FileId { get; set; }

}
