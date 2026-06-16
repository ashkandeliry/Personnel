using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserDetail
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string? Biography { get; set; }

    public int? StateNavigationId { get; set; }

    public bool? NotificationByEmail { get; set; }

    public bool? NotificationByPanel { get; set; }

    public bool? NotificationBySms { get; set; }

    public bool? SendUserAndPass { get; set; }

    public Guid? SignatureId { get; set; }

    public Guid? CoverLetterId { get; set; }

    public Guid? ResumeId { get; set; }

    public Guid? VoiceId { get; set; }

    public string? IndustryNo { get; set; }

    public int? PlaceOfIssueCityId { get; set; }

    public int? YearExperience { get; set; }

    public byte? AdaptationWithOldCompanies { get; set; }

    public byte? AdaptationWithCurrentCompanies { get; set; }

    public byte? AdaptationWithLowerSalary { get; set; }

    public int? AdaptationDistanceLimit { get; set; }

    public int? MaxDegree { get; set; }

    public int? AdaptationWithCompanyPersonalMin { get; set; }

    public int? AdaptationWithCompanyPersonalMax { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public string? OtpCode { get; set; }

    public string? Insurancenumber { get; set; }

    public string? BirthCertificateNumber { get; set; }

    public DateTime? EmploymentDate { get; set; }

    public string? EmployeeCode { get; set; }

    public string? Numberofchildren { get; set; }

    public string? Country { get; set; }

    public string? CityOfResidence { get; set; }

    public string? OrganizationalRank { get; set; }

    public int? NationalityId { get; set; }

    public string? Provinceofresidence { get; set; }

    public string? Workgroup { get; set; }

    public string? Address { get; set; }

    public Guid? FileId { get; set; }

    public string? PreviousResume { get; set; }

    public bool? IsApproved { get; set; }

    public bool? IsDarkMode { get; set; }

    public string? FatherName { get; set; }

    public string? Tell { get; set; }

    public bool? IsForeign { get; set; }

    public int? State { get; set; }

    public int? UserType { get; set; }

    public string? PostalCode { get; set; }

    public int? ESignState { get; set; }

    public DateTime? ESignExpDate { get; set; }

    public decimal? RequestedSalary { get; set; }

    public bool? IsHeadOfHouseHold { get; set; }

    public string? CertificateCode { get; set; }

    public int? IntroductionMethode { get; set; }

    public string? IntroducerId { get; set; }

    public virtual User User { get; set; } = null!;
}
