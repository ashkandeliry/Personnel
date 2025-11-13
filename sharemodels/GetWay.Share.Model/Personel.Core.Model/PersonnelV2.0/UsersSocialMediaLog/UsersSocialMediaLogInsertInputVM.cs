
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersSocialMediaLogInsertInputVM
{
    public int Id { get; set; }

    public int RecordId { get; set; }

    public long UserId { get; set; }

    public int SocialMediaId { get; set; }

    public string Address { get; set; } = null!;

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
