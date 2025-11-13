
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UsersJobInsertInputVM
{
    
    public string Title { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public decimal Salary { get; set; }

    public string Industry { get; set; } = null!;

    public bool IsActiveYet { get; set; }

    public Guid? WorkSampleFileId { get; set; }

    public string Province { get; set; } = null!;

    public string JobGroup { get; set; } = null!;

    public bool IsFullTime { get; set; }

    public string? Description { get; set; }

}
