
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UsersCourseInsertInputVM
{
    public int UserId { get; set; }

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

}
