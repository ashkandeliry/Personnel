using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class TBLMessageOuputDTO
{
    public long Id { get; set; }

    public string? Text { get; set; }

    public long? ParrentId { get; set; }
    public string? ParrentText { get; set; }

    public DateTime CreationDate { get; set; }
    
    public string? Date { get; set; }
    
    public string? Time { get; set; }

    //public bool Seen { get; set; }

    //public bool IsRemoved { get; set; }

    public bool Edited { get; set; }

    //public string? From { get; set; }

    /// <summary>
    /// Group - Channel - User
    /// </summary>
    public EnvType EnvType { get; set; }

    public long? OrganizationId { get; set; }

    public long? PositionId { get; set; }

    public long? UserId { get; set; }

    public string? FullName { get; set; }

    public bool? Forwared { get; set; }

    public bool? Replied { get; set; }

    public bool Pined { get; set; }

    public Guid? FileId { get; set; }





}
