
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class AssetTypeUpdateInputVM
{
    public int? ParentId { get; set; }

    public string? KeyName { get; set; }

    public int? Value { get; set; }

    public string? Name { get; set; }

    public string? DefaultUrlToOpen { get; set; }

    public string? DefaultUrlToEdit { get; set; }

    public int? Type { get; set; }

    public int? FormRelationType { get; set; }

    public bool? IsInCartable { get; set; }

}
