using System.Collections.Generic;

namespace GetWay.Share.Model.Personel.Core.Model;

public class PermissionRoleDeleteInputVM
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string? KeyName { get; set; }

    public string? PersianName { get; set; }

    public string? RoleName { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime LastModifiedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public int LastModifiedByUserId { get; set; }


}
