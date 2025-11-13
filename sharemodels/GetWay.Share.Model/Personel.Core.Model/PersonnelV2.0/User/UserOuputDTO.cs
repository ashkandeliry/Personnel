
using System.Collections.Generic;
using System.Reflection.PortableExecutable;

namespace PersonelManagement.Core.Model;

public class UserOuputDTO
{
    public long UserId { get; set; }

    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsSuperUser { get; set; }

    public string DisplayName { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public string? NationalCode { get; set; }

    public int? Gender { get; set; }

    public DateTime? BirthDate { get; set; }

    public int? PanelStatus { get; set; }

    public string? FatherName { get; set; }

    public int? UserType { get; set; }

    public bool? IsForeign { get; set; }

    public string? Tell { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public int? MaritalStatusId { get; set; }

    public int? MilitaryStatusId { get; set; }

    public bool? RequiredChangePassword { get; set; }

    public string? Password { get; set; }

    public Guid? PasswordResetToken { get; set; }

    public DateTime? PasswordExpiration { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public UserOuputDTO_On_UserDetailOuputDTO Detail { get; set; }





}


public class UserOuputDTO_On_UserDetailOuputDTO
{
    public long Id { get; set; }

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

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

}
