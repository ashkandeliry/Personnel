using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserPermission
{
    public long Id { get; set; }

    public int? UserOrganizationId { get; set; }

    public int? OrganizationId { get; set; }

    public int? PositionId { get; set; }

    public DateTime ExpireDate { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual ICollection<AssetPermission> AssetPermissions { get; set; } = new List<AssetPermission>();

    public virtual Position? Position { get; set; }

    public virtual UserOrganization? UserOrganization { get; set; }
}
