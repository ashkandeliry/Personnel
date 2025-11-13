using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UsersSocialMedium
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long SocialMediaId { get; set; }

    public string Address { get; set; } = null!;

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual SocialMedium SocialMedia { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
