
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class PackageRoleOuputDTO
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    public PackageRoleOuputDT_On_PackageOuputDTO Package { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

}


public class PackageRoleOuputDT_On_PackageOuputDTO
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public int MaxUserNumber { get; set; }

    public int MaxAdminNumber { get; set; }

    public string? Description { get; set; }

    public int Price { get; set; }

    public int MonthsDuration { get; set; }

    public int MaxJobIdNumber { get; set; }

}

