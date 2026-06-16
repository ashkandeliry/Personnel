using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserOrganization
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public int? OrganizationId { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public int? ExtraGrade { get; set; }

    public DateTime? ExtraGradeExpiration { get; set; }

    public int? MaximumFloatingGrade { get; set; }

    public int? OrganizationScaleId { get; set; }

    public int? JobSimilarityScore { get; set; }

    public int? OrganizationSizeScore { get; set; }

    public int? RemainingLeave { get; set; }

    public string? InsuranceId { get; set; }

    public bool? IsAdmin { get; set; }

    public int? DefaultOrganizationId { get; set; }

    public int? PersonnelCode { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual Organization? Organization { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserAccessLevel> UserAccessLevels { get; set; } = new List<UserAccessLevel>();

    public virtual ICollection<UserJob> UserJobs { get; set; } = new List<UserJob>();

    public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
}
