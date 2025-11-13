
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserOrganizationLogUpdateInputVM
{
    public int Id { get; set; }

    public int RecordId { get; set; }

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

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
