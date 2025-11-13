
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class RoleDeleteInputVM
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
