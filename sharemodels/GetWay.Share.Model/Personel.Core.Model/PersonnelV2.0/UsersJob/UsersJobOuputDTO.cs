
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersJobOuputDTO
{
    public int Id { get; set; }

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

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public bool IsDelete { get; set; }
    public User_On_UsersJobGetInputVM User { get; set; } = null!;

}


public class User_On_UsersJobGetInputVM
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
}