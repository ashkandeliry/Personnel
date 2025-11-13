using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class PermissionRole
{
    public long Id { get; set; }

    public long? ParentId { get; set; }

    public string? KeyName { get; set; }

    public string? Name { get; set; }

    public string? RoleName { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual ICollection<PermissionRole> InverseParent { get; set; } = new List<PermissionRole>();

    public virtual PermissionRole? Parent { get; set; }
}
