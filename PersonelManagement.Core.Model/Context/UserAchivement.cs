using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserAchivement
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int Year { get; set; }

    public int Month { get; set; }

    public Guid? AttachmentId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public bool? IsActiveYet { get; set; }

    public virtual User User { get; set; } = null!;
}
