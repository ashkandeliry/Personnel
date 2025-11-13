
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserOrganizationListOuputDTO
{
    public int Id { get; set; }

    public UserOuputDTO_On_UserOrganizationListOuputDTO User { get; set; }

    public OrganizationOuputDTO_On_UserOrganizationListOuputDTO Organization { get; set; }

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


public class UserOuputDTO_On_UserOrganizationListOuputDTO
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
public class OrganizationOuputDTO_On_UserOrganizationListOuputDTO
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? NationalCode { get; set; }

    public string? RegisterNumber { get; set; }

    public DateTime? RegisterDate { get; set; }

    public string? Description { get; set; }

    public string? Tell { get; set; }

    public string? Message { get; set; }

    public string? LogoUrl { get; set; }

    public string? Link { get; set; }

    public int? IndustryId { get; set; }

    public string? EconomicCode { get; set; }

    public string? Email { get; set; }

    public string? AttachmenFiletUrl { get; set; }

    public bool? IsChartLinkActive { get; set; }

    public int? EmployeeNumber { get; set; }

    public string? Vision { get; set; }

    public int? OrgCategoryId { get; set; }

    public string? Mission { get; set; }

    public string? PublicChartLink { get; set; }

    public int? PackageId { get; set; }

    public DateTime? PackageExpirationDate { get; set; }

    public int? DefaultOrgPlaceId { get; set; }

    public string? EmailImap { get; set; }

    public int? EmailPort { get; set; }

    public string? EmailUserName { get; set; }

    public string? EmailPassword { get; set; }

    public string? EmployeeRangeNumber { get; set; }

    public int? AssessmentCycleDays { get; set; }

    public bool? IsHolding { get; set; }

    public int? HrResponsibleUserId { get; set; }

    public int? SmsLeft { get; set; }

    public Guid? Token { get; set; }

    public int? Ceoid { get; set; }


}

