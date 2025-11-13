using GetWay.Share.Model.Enums;
using System;
using System.Collections.Generic;
using GetWay.Share.Model.Enums;

namespace Massaging.Core.Model;

public class GroupAttachmentDTO
{
    public FileTypes FileType { get; set; }
    public string Url { get; set; }
    public int? FileSize { get; set; }
    public string? FileTime { get; set; }
}
public class TBLGroupOuputDTO
{
    public long Id { get; set; }

    public DateTime CreationDate { get; set; }

    public int OrganId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public EnvType Type { get; set; }

    public string UserName { get; set; } = null!;

    public bool NotificationStatus { get; set; }
    public bool UnseenStatus { get; set; }
    public long GroupMembersCount { get; set; }

    public string FileData { get; set; }

    public bool Pined { get; set; }
    public List<GroupAttachmentDTO> Attachments { get; set; }


}
