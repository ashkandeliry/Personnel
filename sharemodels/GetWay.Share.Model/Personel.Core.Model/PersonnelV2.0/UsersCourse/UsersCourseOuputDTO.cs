
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserCourseOuputDTO
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Title { get; set; }

    public long CourseId { get; set; }
    public long InstitutionId { get; set; }

    public int? Level { get; set; }

    public int? Duration { get; set; }

    public int? Year { get; set; }

    public Guid? FileId { get; set; }

    public byte? GradeValueType { get; set; }

    public decimal? FromNumber { get; set; }

    public decimal? ToNumber { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

}
public class UserCourseListOuputDTO
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Title { get; set; }

    public string CourseName { get; set; }

    public int? Year { get; set; }

    public string? Description { get; set; }
}