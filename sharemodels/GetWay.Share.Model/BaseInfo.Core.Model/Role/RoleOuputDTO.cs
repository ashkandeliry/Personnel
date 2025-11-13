using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class RoleOuputDTO
{
    public long Id { get; set; }

    public long? ParentId { get; set; }

    public string? Name { get; set; }
    public string? KeyName { get; set; }

    public string? PersianName { get; set; }

    public string? RoleName { get; set; }


}
