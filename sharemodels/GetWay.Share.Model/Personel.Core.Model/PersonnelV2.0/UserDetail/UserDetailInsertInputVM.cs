
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UserDetailInsertInputVM
{
    public long UserId { get; set; }
    public string? Biography { get; set; }

    public int? StateNavigationId { get; set; }

    public bool? NotificationByEmail { get; set; }

    public bool? NotificationByPanel { get; set; }
    public string? OtpCode { get; set; }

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

}
