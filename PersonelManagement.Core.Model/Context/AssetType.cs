using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class AssetType
{
    public long Id { get; set; }

    public long? ParentId { get; set; }

    public string? KeyName { get; set; }

    public int? Value { get; set; }

    public string? Name { get; set; }

    public string? DefaultUrlToOpen { get; set; }

    public string? DefaultUrlToEdit { get; set; }

    public int? Type { get; set; }

    public int? FormRelationType { get; set; }

    public bool? IsInCartable { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual ICollection<AssetRole> AssetRoles { get; set; } = new List<AssetRole>();
}
