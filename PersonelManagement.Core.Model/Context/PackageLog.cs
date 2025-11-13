using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class PackageLog
{
    public long Id { get; set; }

    public long RecordId { get; set; }

    public string Name { get; set; } = null!;

    public int MaxUserNumber { get; set; }

    public int MaxAdminNumber { get; set; }

    public string? Description { get; set; }

    public int Price { get; set; }

    public int MonthsDuration { get; set; }

    public int MaxJobIdNumber { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }
}
