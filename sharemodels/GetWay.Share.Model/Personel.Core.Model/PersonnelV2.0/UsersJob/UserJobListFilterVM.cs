using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserJobListFilterVM
{

    public required long UserId { get; set; }

    public string? Title { get; set; } = null!;

    public string? CompanyName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public decimal Salary { get; set; }

    public long IndustryId { get; set; }

    public bool IsActiveYet { get; set; }

    public Guid? WorkSampleFileId { get; set; }

    public long ProvinceId { get; set; }

    public long JobGroupId { get; set; }

    public bool IsFullTime { get; set; }

    public string? Description { get; set; }

    public int? WorkType { get; set; }

    public bool? IsApproved { get; set; }
}
