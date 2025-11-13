using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace GetWay.Core.Model
{
    public class SalaryRulingGetGroupUsersVM
    {
        [JsonProperty("GroupBy")]
        public GroupiCreateRulingBy GroupBy { get; set; }

        [JsonProperty("Id")]
        public int Id { get; set; }
    }
    public class PersonnelByMonthAndYearAndOrgIdVM
    {
        [JsonProperty("OrgId")]
        public int OrgId { get; set; }
        [JsonProperty("Month")]
        public int Month { get; set; }
        [JsonProperty("Year")]
        public int Year { get; set; }

    }
    public class PersonnelBySection
    {
        [JsonProperty("SectionId")]
        public int SectionId { get; set; }
        [JsonProperty("Section")]
        public PersonnelBySectionSplitor Section { get; set; }

    }
    public class GetPersonnelInfoForSalaryInputDTO
    {
        [JsonProperty("page_Index")]
        public int? page_Index { get; set; } = 1;
        [JsonProperty("page_Size")]
        public int? page_Size { get; set; } = 1;
        [JsonProperty("filters")]
        public List<GetPersonnelInfoForSalaryFiltersDTO> filters { get; set; }
    }
    public class GetPersonnelInfoForSalaryFiltersDTO
    {
        [JsonProperty("EmployeeId")]
        public long EmployeeId { get; set; }
        [JsonProperty("FullName")]
        public string FullName { get; set; }
        [JsonProperty("PositionId")]
        public int? PositionId { get; set; }
        [JsonProperty("PositionTitle")]
        public string? PositionTitle { get; set; }
        [JsonProperty("JobId")]
        public int? JobId { get; set; }
        [JsonProperty("JobTitle")]
        public string? JobTitle { get; set; }
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        [JsonProperty("EmployementDate")]
        public DateTime EmployementDate { get; set; }
        [JsonProperty("OrganizationTitle")]
        public string OrganizationTitle { get; set; }

        [JsonProperty("AttachmentId")]
        public Guid? AttachmentId { get; set; }

        [JsonProperty("Year")]
        public int? Year { get; set; }
    }


    public class GetPersonnelInfoForSalaryDTO
    {
        [JsonProperty("EmployeeId")]
        public long EmployeeId { get; set; }

        [JsonProperty("FullName")]
        public string FullName { get; set; }

        [JsonProperty("PositionId")]
        public int? PositionId { get; set; }

        [JsonProperty("PositionTitle")]
        public string? PositionTitle { get; set; }

        [JsonProperty("JobId")]
        public int? JobId { get; set; }

        [JsonProperty("JobTitle")]
        public string? JobTitle { get; set; }

        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }

        [JsonProperty("EmployementDate")]
        public DateTime EmployementDate { get; set; }

        [JsonProperty("OrganizationTitle")]
        public string? OrganizationTitle { get; set; }

        [JsonProperty("AttachmentId")]
        public Guid? AttachmentId { get; set; }

        [JsonProperty("TotalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("PaySlipId")]
        public Guid? PaySlipId { get; set; }

    }

    public class SalaryPaySlipUserFroResportDTO
    {
        [JsonProperty("EmployeeId")]
        public long EmployeeId { get; set; }
        
        [JsonProperty("FullName")]
        public string FullName { get; set; }
        
        [JsonProperty("PositionId")]
        public long? PositionId { get; set; }
        
        [JsonProperty("PositionTitle")]
        public string? PositionTitle { get; set; }
        
        [JsonProperty("JobId")]
        public long? JobId { get; set; }
        
        [JsonProperty("JobTitle")]
        public string? JobTitle { get; set; }
        
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        [JsonProperty("OrganizationTitle")]
        public string OrganizationTitle { get; set; }

        [JsonProperty("EmployementDate")]
        public DateTime EmployementDate { get; set; }

        [JsonProperty("AttachmentId")]
        public Guid? AttachmentId { get; set; }

        [JsonProperty("TotalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("PaySlipId")]
        public Guid? PaySlipId { get; set; }

    }


    public class UserCreateVM
    {

        public string Username { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public bool IsSuperUser { get; set; }

        public string DisplayName { get; set; } = null!;

        public bool UpdatePassword { get; set; }

        public string? NationalCode { get; set; }

        public string? Mobile { get; set; }

        public int? State { get; set; }

        public int? Gender { get; set; }

        public string? BirthDate { get; set; }

        public int? MilitaryStatusId { get; set; }

        public int? AddressCityId { get; set; }

        public int? DefaultOrganizationId { get; set; }

        public int? MaritalStatus { get; set; }

        public int? NationalityId { get; set; }

        public int? PanelStatus { get; set; }

        public byte? AdaptationWithOldCompanies { get; set; }

        public byte? AdaptationWithCurrentCompanies { get; set; }

        public byte? AdaptationWithLowerSalary { get; set; }

        public int? AdaptationDistanceLimit { get; set; }

        public int? YearExperience { get; set; }

        public int? MaxDegree { get; set; }

        public int? RequestedSalary { get; set; }

        public int? AdaptationWithCompanyPersonalMin { get; set; }

        public int? AdaptationWithCompanyPersonalMax { get; set; }

        public int? InsertOrganizationId { get; set; }

        public int? InsertMethodId { get; set; }

        public int? InsertModeId { get; set; }

        public Guid? PasswordResetToken { get; set; }

        public string? PasswordResetExpiration { get; set; }

        public string Password { get; set; } = null!;

        public UserDetailCreateVM userDetail { get; set; }

        public UserOrganizationCreateVM userOrganization { get; set; }

        public UserRoleCreateVM userRole { get; set; }
    }
    public class UserOrganizationCreateVM
    {
        public long? OrganizationId { get; set; }

        public string ExpirationDate { get; set; }

        public string? PersonnelCode { get; set; }

        public int? ExtraGrade { get; set; }

        public string ExtraGradeExpiration { get; set; }

        public int? MaximumFloatingGrade { get; set; }

        public long? Salary { get; set; }

        public int? OrganizationScaleId { get; set; }

        public int? JobSimilarityScore { get; set; }

        public int? OrganizationSizeScore { get; set; }

        public int? RemainingLeave { get; set; }

        public string? InsuranceId { get; set; }

        public bool? ReqiredChangePassword { get; set; }
    }
    public class UserDetailCreateVM
    {
        public int? UserType { get; set; }

        public string? Biography { get; set; }

        public string? Tell { get; set; }

        public string? PostalCode { get; set; }

        public string? Instagram { get; set; }

        public string? Linkedin { get; set; }

        public string? Dribbble { get; set; }

        public string? Pinterest { get; set; }

        public string? GooglePlus { get; set; }

        public string? OtherSocials { get; set; }

        public byte? NotificationByEmail { get; set; }

        public byte? NotificationBySms { get; set; }

        public byte? NotificationByPanel { get; set; }
        public byte? NumberOfChildren { get; set; }
        public bool? IsHeadeOfHousehold { get; set; }
        public int? SkyroomUserId { get; set; }
        public string? SkyroomUserName { get; set; }
        public string? SkyroomPassword { get; set; }
        public string? EmployeePlaceIssue { get; set; }
        public string? EmployeeCertificateCode { get; set; }
        public string? EmployeeFatherName { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }
        public int? IntroductionMethod { get; set; }
        public string? Introdued { get; set; }
        public string? Address { get; set; }
        public string? LastIpAddress { get; set; }

        public bool? IsForeign { get; set; }

        public string? Email { get; set; }

    }
    public class UserRoleCreateVM
    {
        public int UserRoleId { get; set; }

        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

    }

    public class ForgetPasswordByUserNameVM
    {
        public string Username { get; set; } = null!;

        public string Phone { get; set; } = null!;

    }
    public class ForgetPasswordByEmailVM
    {
        public string Email { get; set; } = null!;
    }

    public class UserUpdateVM
    {
        public long UserId { get; set; }

        public string Username { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public bool IsSuperUser { get; set; }

        public string DisplayName { get; set; } = null!;

        public bool UpdatePassword { get; set; }

        public int? DefaultOrganizationId { get; set; }

        public string? NationalCode { get; set; }

        public string? Mobile { get; set; }

        public int? State { get; set; }

        public int? Gender { get; set; }

        public string? BirthDate { get; set; }

        public int? MilitaryStatusId { get; set; }

        public int? AddressCityId { get; set; }

        public int? MaritalStatus { get; set; }

        public int? NationalityId { get; set; }

        public int? PanelStatus { get; set; }

        public byte? AdaptationWithOldCompanies { get; set; }

        public byte? AdaptationWithCurrentCompanies { get; set; }

        public byte? AdaptationWithLowerSalary { get; set; }

        public byte? AdaptationDistanceLimit { get; set; }

        public int? YearExperience { get; set; }

        public int? MaxDegree { get; set; }

        public int? RequestedSalary { get; set; }

        public int? AdaptationWithCompanyPersonalMin { get; set; }

        public int? AdaptationWithCompanyPersonalMax { get; set; }

        public int? InsertOrganizationId { get; set; }

        public int? InsertMethodId { get; set; }

        public int? InsertModeId { get; set; }

        public Guid? PasswordResetToken { get; set; }

        public string? PasswordResetExpiration { get; set; }

        public string Password { get; set; } = null!;

        public UserDetailUpdateVM userDetail { get; set; }
    }
    public class UserOrganizationUpdateVM
    {
        public long Id { get; set; }

        public int? OrganizationId { get; set; }

        public string ExpirationDate { get; set; }

        public string? PersonnelCode { get; set; }

        public int? ExtraGrade { get; set; }

        public string ExtraGradeExpiration { get; set; }

        public int? MaximumFloatingGrade { get; set; }

        public long? Salary { get; set; }

        public int? OrganizationScaleId { get; set; }

        public int? JobSimilarityScore { get; set; }

        public int? OrganizationSizeScore { get; set; }

        public int? RemainingLeave { get; set; }

        public string? InsuranceId { get; set; }

        public bool? ReqiredChangePassword { get; set; }
    }
    public class UserDetailUpdateVM
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string? Biography { get; set; }

        public int? UserType { get; set; }

        public string? Tell { get; set; }

        public string? PostalCode { get; set; }

        public string? Instagram { get; set; }

        public string? Linkedin { get; set; }

        public string? Dribbble { get; set; }

        public string? Pinterest { get; set; }

        public string? GooglePlus { get; set; }

        public string? OtherSocials { get; set; }

        public byte? NotificationByEmail { get; set; }

        public byte? NotificationBySms { get; set; }

        public byte? NotificationByPanel { get; set; }
        public int? NumberOfChildren { get; set; }
        public bool? IsHeadeOfHousehold { get; set; }
        public int? SkyroomUserId { get; set; }
        public string? SkyroomUserName { get; set; }
        public string? SkyroomPassword { get; set; }
        public string? EmployeePlaceIssue { get; set; }
        public string? EmployeeCertificateCode { get; set; }
        public string? EmployeeFatherName { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }
        public int? IntroductionMethod { get; set; }
        public string? Introdued { get; set; }
        public string? Address { get; set; }
        public string? LastIpAddress { get; set; }

        public bool? IsForeign { get; set; }

        public string? Email { get; set; }
    }
    public class UserRoleUpdateVM
    {
        public long UserRoleId { get; set; }

        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

        public int RoleId { get; set; }

        public RoleDto RoleDto { get; set; }
    }

    public class SmallUserDto
    {
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int DefaultOrganizationId { get; set; }
        public string DisplayName
        {
            get { return this.FirstName + " " + this.LastName; }
        }
        public string CurentOrgRoleName { get; set; }
        public string PersonnelCode { get; set; } = "";
        private string nationalCode;
        private string mobile;
        public string NationalCode { get; set; }
        public string CurentOrgRoleNames { get; set; }
        public int PanelStatus { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
        public string ProfileVersion
        {
            get
            {
                return this.LastModifiedOnDate.ToString().Replace("/", "").Replace(":", "").Replace(" ", "").Replace("ب.ظ", "").Replace("ق.ظ", "");
            }
        }
        public bool EsignState { get; set; }
        public string EsignExpiresAt { get; set; }
        public int State { get; set; }
        public string Mobile { get; set; }
    }

    public class UserDTO
    {
        public long UserId { get; set; }

        public string Username { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public bool IsSuperUser { get; set; }

        public string DisplayName { get; set; } = null!;

        public bool UpdatePassword { get; set; }

        public bool IsDeleted { get; set; }

        public long? CreatedByUserId { get; set; }

        public DateTime? CreatedOnDate { get; set; }

        public long? LastModifiedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? DefaultOrganizationId { get; set; }

        public string? NationalCode { get; set; }

        public string? Mobile { get; set; }

        public int? State { get; set; }

        public int? Gender { get; set; }

        public DateTime? BirthDate { get; set; }

        public int? MilitaryStatusId { get; set; }

        public int? AddressCityId { get; set; }

        public int? MaritalStatus { get; set; }

        public int? NationalityId { get; set; }

        public int? PanelStatus { get; set; }

        public byte? AdaptationWithOldCompanies { get; set; }

        public byte? AdaptationWithCurrentCompanies { get; set; }

        public byte? AdaptationWithLowerSalary { get; set; }

        public int? AdaptationDistanceLimit { get; set; }

        public int? YearExperience { get; set; }

        public int? MaxDegree { get; set; }

        public int? RequestedSalary { get; set; }

        public int? AdaptationWithCompanyPersonalMin { get; set; }

        public int? AdaptationWithCompanyPersonalMax { get; set; }

        public int? InsertOrganizationId { get; set; }

        public int? InsertMethodId { get; set; }

        public int? InsertModeId { get; set; }

        public Guid? PasswordResetToken { get; set; }

        public DateTime? PasswordResetExpiration { get; set; }

        public string Password { get; set; } = null!;

        public UserDetailDTO userDetail { get; set; }

        public List<UserOrganizationDTO> userOrganization { get; set; }

        public List<UserPositionDto> userPosition { get; set; }
    }
    public class UserOrganizationDTO
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public int? OrganizationId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public DateTime LastModifiedOnDate { get; set; }

        public long CreatedByUserId { get; set; }

        public long LastModifiedByUserId { get; set; }

        public string ExpirationDate { get; set; }

        public string? PersonnelCode { get; set; }

        public int? ExtraGrade { get; set; }

        public string ExtraGradeExpiration { get; set; }

        public int? MaximumFloatingGrade { get; set; }

        public long? Salary { get; set; }

        public int? OrganizationScaleId { get; set; }

        public int? JobSimilarityScore { get; set; }

        public int? OrganizationSizeScore { get; set; }

        public int? RemainingLeave { get; set; }

        public string? InsuranceId { get; set; }

        public bool? ReqiredChangePassword { get; set; }
    }
    public class UserDetailDTO
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string? Biography { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public DateTime LastModifiedOnDate { get; set; }

        public long CreatedByUserId { get; set; }

        public long LastModifiedByUserId { get; set; }

        public int? UserType { get; set; }

        public string? Tell { get; set; }

        public string? PostalCode { get; set; }

        public string? Instagram { get; set; }

        public string? Linkedin { get; set; }

        public string? Dribbble { get; set; }

        public string? Pinterest { get; set; }

        public string? GooglePlus { get; set; }

        public string? OtherSocials { get; set; }

        public byte? NotificationByEmail { get; set; }

        public byte? NotificationBySms { get; set; }

        public byte? NotificationByPanel { get; set; }
        public int? NumberOfChildren { get; set; }
        public bool? IsHeadeOfHousehold { get; set; }
        public int? SkyroomUserId { get; set; }
        public string? SkyroomUserName { get; set; }
        public string? SkyroomPassword { get; set; }
        public string? EmployeePlaceIssue { get; set; }
        public string? EmployeeCertificateCode { get; set; }
        public string? EmployeeFatherName { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }
        public int? IntroductionMethod { get; set; }
        public string? Introdued { get; set; }
        public string? Address { get; set; }
        public string? LastIpAddress { get; set; }

        public bool? IsForeign { get; set; }

        public string? Email { get; set; }

        public PlaceDto PlaceDto { get; set; }
    }
    public class UserRoleDTO
    {
        public long UserRoleId { get; set; }

        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

        public long? CreatedByUserId { get; set; }



        public long? LastModifiedByUserId { get; set; }



        public long UserId { get; set; }

        public int RoleId { get; set; }

        public RoleDto RoleDto { get; set; }
    }

    public class UserListVM
    {
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }

        public string? FullName { get; set; }
    }
    public class UploadUserProfile
    {
        public required int UserId { get; set; }
        public required IFormFile Profile { get; set; }
    }
    public class UploadUserSignature
    {
        public required int UserId { get; set; }
        public required IFormFile Signature { get; set; }
    }
    public class UserFiles
    {
        public required long UserId { get; set; }
        public string? SignatureUrl { get; set; }
        public string? ProfileUrl { get; set; }
    }
}
