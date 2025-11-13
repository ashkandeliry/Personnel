
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class PermissionRoleLogDeleteInputVM
{
    public int Id { get; set; }

    public int? RecordId { get; set; }

    public int? ParentId { get; set; }

    public string? KeyName { get; set; }

    public string? PersianName { get; set; }

    public string? RoleName { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
