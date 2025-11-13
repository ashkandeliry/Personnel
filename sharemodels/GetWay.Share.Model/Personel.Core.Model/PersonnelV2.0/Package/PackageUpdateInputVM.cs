
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class PackageUpdateInputVM
{

    public string Name { get; set; } = null!;

    public int MaxUserNumber { get; set; }

    public int MaxAdminNumber { get; set; }

    public string? Description { get; set; }

    public int Price { get; set; }

    public int MonthsDuration { get; set; }

    public int MaxJobIdNumber { get; set; }

}
