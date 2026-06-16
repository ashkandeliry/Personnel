using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class Position
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public int? OrganizationId { get; set; }

    public long? Type { get; set; }

    public string? Color { get; set; }

    public long? JobId { get; set; }

    public bool? IsCollapse { get; set; }

    public int? PositionType { get; set; }

    public string? Name { get; set; }

    public int? Level { get; set; }

    public bool? IsDeleted { get; set; }

    public string? JobName { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual Organization? Organization { get; set; }

    public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();

    public virtual ICollection<UserPosition> UserPositions { get; set; } = new List<UserPosition>();
}
