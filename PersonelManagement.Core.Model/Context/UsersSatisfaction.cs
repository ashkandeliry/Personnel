using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UsersSatisfaction
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public byte SatisfactionType { get; set; }

    public int OrganizationId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public int? PositionId { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
