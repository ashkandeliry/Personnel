
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;
using MediatR;

namespace PersonelManagement.Core.Model;

public class DocumentTypeInsertInputVM
{
    public string Title { get; set; } = null!;
    public int Code { get; set; }
}
