using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserCourse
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

    public int? GradeValueType { get; set; }

    public decimal? FromNumber { get; set; }

    public decimal? ToNumber { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public bool IsDelete { get; set; }

    public int? Degree { get; set; }

    public bool? IsActiveYet { get; set; }

    public virtual User User { get; set; } = null!;
}
