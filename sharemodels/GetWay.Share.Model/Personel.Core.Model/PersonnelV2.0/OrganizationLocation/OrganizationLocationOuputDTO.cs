
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class OrganizationLocationOuputDTO
{
    public long Id { get; set; }

    public OrganizationOuputDTO_On_OrganizationLocationOuputDTO? Organization { get; set; }

    public Guid? AttachmentId { get; set; }

    public string Title { get; set; } = null!;

    public string? Url { get; set; }

    public int? CityId { get; set; }

    public string? ManagerName { get; set; }

    public string? Address { get; set; }

    public string? Description { get; set; }

    public string? Lat { get; set; }

    public string? Lang { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

}

public class OrganizationOuputDTO_On_OrganizationLocationOuputDTO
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

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
