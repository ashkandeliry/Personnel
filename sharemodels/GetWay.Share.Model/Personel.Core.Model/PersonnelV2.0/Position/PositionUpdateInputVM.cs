
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class PositionUpdateInputVM
{
    public int? ParentId { get; set; }

    public int? OrganizationId { get; set; }

    public int? Type { get; set; }

    public string? Color { get; set; }

    public int? JobId { get; set; }

    public bool? IsCollapse { get; set; }

    public int? PositionType { get; set; }

    public string? Name { get; set; }

    public int? Level { get; set; }

    public bool? IsDeleted { get; set; }

    public string? JobName { get; set; }

}
