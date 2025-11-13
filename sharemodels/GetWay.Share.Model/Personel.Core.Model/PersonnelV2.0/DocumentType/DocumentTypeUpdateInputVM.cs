
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class DocumentTypeUpdateInputVM
{
    public string Title { get; set; } = null!;

    public int Code { get; set; }
}
