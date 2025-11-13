
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserDeleteInputVM
{
    public long UserDeleteInputVMId { get; set; }

    public string UserDeleteInputVMname { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsSuperUserDeleteInputVM { get; set; }

    public string DisplayName { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public string? NationalCode { get; set; }

    public int? Gender { get; set; }

    public DateTime? BirthDate { get; set; }

    public int? PanelStatus { get; set; }

    public string? FatherName { get; set; }

    public int? UserDeleteInputVMType { get; set; }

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

    public int CreatedByUserDeleteInputVMId { get; set; }

    public long? LastModifiedByUserDeleteInputVMId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserDeleteInputVMId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }







}
