
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class PackageLogUpdateInputVM
{
    public int Id { get; set; }

    public int RecordId { get; set; }

    public string Name { get; set; } = null!;

    public int MaxUserNumber { get; set; }

    public int MaxAdminNumber { get; set; }

    public string? Description { get; set; }

    public int Price { get; set; }

    public int MonthsDuration { get; set; }

    public int MaxJobIdNumber { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
