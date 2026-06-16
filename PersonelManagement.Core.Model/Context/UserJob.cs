using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserJob
{
    public long Id { get; set; }

    public int UserOrganizationId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public decimal Salary { get; set; }

    public long IndustryId { get; set; }

    public bool IsActiveYet { get; set; }

    public Guid? WorkSampleFileId { get; set; }

    public long ProvinceId { get; set; }

    public long JobGroupId { get; set; }

    public bool IsFullTime { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public bool IsDelete { get; set; }

    public long? JobId { get; set; }

    public bool? IsApproved { get; set; }

    public int? WorkType { get; set; }

    public byte? RecordStatus { get; set; }

    public string? Grade { get; set; }

    public int? Score { get; set; }

    public string? PointsRequired { get; set; }

    public virtual UserOrganization UserOrganization { get; set; } = null!;
}
