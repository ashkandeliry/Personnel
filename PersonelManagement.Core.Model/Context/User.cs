using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class User
{
    public long UserId { get; set; }

    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsSuperUser { get; set; }

    public string DisplayName { get; set; } = null!;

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

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public long? DefaultOrganizationId { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<UserAchivement> UserAchivements { get; set; } = new List<UserAchivement>();

    public virtual ICollection<UserContract> UserContracts { get; set; } = new List<UserContract>();

    public virtual ICollection<UserCourse> UserCourses { get; set; } = new List<UserCourse>();

    public virtual ICollection<UserDetail> UserDetails { get; set; } = new List<UserDetail>();

    public virtual ICollection<UserEducation> UserEducations { get; set; } = new List<UserEducation>();

    public virtual ICollection<UserHealthRecord> UserHealthRecords { get; set; } = new List<UserHealthRecord>();

    public virtual ICollection<UserJob> UserJobs { get; set; } = new List<UserJob>();

    public virtual ICollection<UserOrganization> UserOrganizations { get; set; } = new List<UserOrganization>();

    public virtual ICollection<UserPosition> UserPositions { get; set; } = new List<UserPosition>();

    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

    public virtual ICollection<UsersLocation> UsersLocations { get; set; } = new List<UsersLocation>();

    public virtual ICollection<UsersSatisfaction> UsersSatisfactions { get; set; } = new List<UsersSatisfaction>();

    public virtual ICollection<UsersSocialMedium> UsersSocialMedia { get; set; } = new List<UsersSocialMedium>();
}
