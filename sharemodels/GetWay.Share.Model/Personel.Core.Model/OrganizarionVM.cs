using HRBoxLibrary.Helper.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateOrganizarionVM: MultiLanguageVM
    {
        public string? Name { get; set; }

        public string? NationalCode { get; set; }

        public string? RegisterNumber { get; set; }

        public int CreatedByUserId { get; set; }

        public int LastModifiedByUserId { get; set; }

        public string? Description { get; set; }

        public string? Address { get; set; }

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

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }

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

        public int? State { get; set; }
    }
    
    public class UpdateOrganizarionVM
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? NationalCode { get; set; }

        public string? RegisterNumber { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public DateTime LastModifiedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public int LastModifiedByUserId { get; set; }

        public string? Description { get; set; }

        public string? Address { get; set; }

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

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }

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

        public int? State { get; set; }
    }
    public class OrganizarionForUserOrgsDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }
    }

    //public class OrganizarionDto
    //{
    //    public int Id { get; set; }

    //    public string? Name { get; set; }

    //    public string? NationalCode { get; set; }

    //    public string? RegisterNumber { get; set; }

    //    public DateTime? RegisterDate { get; set; }

    //    public DateTime CreatedOnDate { get; set; }

    //    public DateTime LastModifiedOnDate { get; set; }

    //    public long CreatedByUserId { get; set; }

    //    public long LastModifiedByUserId { get; set; }

    //    public string? Description { get; set; }

    //    public string? Address { get; set; }

    //    public string? Tell { get; set; }

    //    public string? Message { get; set; }

    //    public string? LogoUrl { get; set; }

    //    public string? Link { get; set; }

    //    public int? IndustryId { get; set; }

    //    public string? EconomicCode { get; set; }

    //    public string? Email { get; set; }

    //    public string? AttachmenFiletUrl { get; set; }

    //    public bool? IsChartLinkActive { get; set; }

    //    public int? EmployeeNumber { get; set; }

    //    public string? Vision { get; set; }

    //    public int? OrgCategoryId { get; set; }

    //    public string? Mission { get; set; }

    //    public string? PublicChartLink { get; set; }

    //    public int? PackageId { get; set; }

    //    public DateTime? PackageExpirationDate { get; set; }

    //    public string? Latitude { get; set; }

    //    public string? Longitude { get; set; }

    //    public int? DefaultOrgPlaceId { get; set; }

    //    public string? EmailImap { get; set; }

    //    public int? EmailPort { get; set; }

    //    public string? EmailUserName { get; set; }

    //    public string? EmailPassword { get; set; }

    //    public string? EmployeeRangeNumber { get; set; }

    //    public int? AssessmentCycleDays { get; set; }

    //    public bool? IsHolding { get; set; }

    //    public int? HrResponsibleUserId { get; set; }

    //    public int? SmsLeft { get; set; }

    //    public string? Token { get; set; }

    //    public int? Ceoid { get; set; }

    //    public int? State { get; set; }
    //}
    public class OrganizarionListVM
    {
        public int? Page_Index { get; set; }
        
        public int? Page_Size { get; set; }

        public string? Name { get; set; }
    }

}
