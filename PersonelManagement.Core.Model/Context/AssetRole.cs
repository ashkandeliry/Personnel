using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class AssetRole
{
    public long Id { get; set; }

    public long RoleId { get; set; }

    public long AssetTypeId { get; set; }

    public int AssetId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual AssetType AssetType { get; set; } = null!;
}
