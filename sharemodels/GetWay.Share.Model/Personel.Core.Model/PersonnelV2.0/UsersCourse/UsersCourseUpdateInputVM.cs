
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UsersCourseUpdateInputVM
{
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
}
