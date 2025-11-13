
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UserUpdateInputVM
{
    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsSuperUserVM { get; set; }

    public int? DefaultOrganizationId { get; set; }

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

    public UserDetailUpdateInputVM? Detail { get; set; }

}
