
using System.Collections.Generic;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;

namespace PersonelManagement.Core.Model;

public class UserInsertInputVM
{
    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsSuperVM { get; set; }

    public string DisplayName { get; set; } = null!;

    public string? NationalCode { get; set; }

    public int? Gender { get; set; }

    public DateTime? BirthDate { get; set; }

    public int? DefaultOrganizationId { get; set; }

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

    public UserDetailInsertInputVM Detail { get; set; }

}
