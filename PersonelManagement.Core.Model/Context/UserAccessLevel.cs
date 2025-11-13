using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserAccessLevel
{
    public long Id { get; set; }

    public byte? LevelType { get; set; }

    public long UserOrganizationId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual UserOrganization UserOrganization { get; set; } = null!;
}
