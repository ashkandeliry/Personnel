using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLGroupInsertInputVM
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public EnvType Type { get; set; }

    public string UserName { get; set; } = null!;

    public bool Pined { get; set; }
    public bool NotificationStatus { get; set; }
    public Guid? FileId { get; set; }
}
