
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class PermissionRoleInsertInputVM
{
    public int? ParentId { get; set; }

    public string? KeyName { get; set; }

    public string? Name { get; set; }

    public string? RoleName { get; set; }


}
