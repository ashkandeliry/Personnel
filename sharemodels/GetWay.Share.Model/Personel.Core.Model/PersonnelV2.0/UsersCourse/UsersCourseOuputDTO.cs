
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersCourseOuputDTO
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public string? Type { get; set; }

    public string? Title { get; set; }

    public string? Level { get; set; }

    public int? Duration { get; set; }

    public string? CenterName { get; set; }

    public int? Year { get; set; }

    public Guid? FileId { get; set; }

    public byte? GradeValueType { get; set; }

    public decimal? FromNumber { get; set; }

    public decimal? ToNumber { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    //public User_On_UsersCourseGetInputVM User { get; set; } = null!;

}

public class User_On_UsersCourseGetInputVM
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
}
