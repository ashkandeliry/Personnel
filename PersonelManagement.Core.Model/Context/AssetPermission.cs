using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class AssetPermission
{
    public int AssetType { get; set; }

    public long AssetId { get; set; }

    public long UserPermissionId { get; set; }

    public bool? HasInherit { get; set; }

    public bool HasAdd { get; set; }

    public bool HasEdit { get; set; }

    public bool HasDelete { get; set; }

    public bool HasView { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public long Id { get; set; }

    public virtual UserPermission UserPermission { get; set; } = null!;
}
