using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class PositionLog
{
    public long Id { get; set; }

    public long? RecordId { get; set; }

    public long? ParentId { get; set; }

    public long? OrganizationId { get; set; }

    public int? Type { get; set; }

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
}
