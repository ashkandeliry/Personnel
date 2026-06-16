using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserEducation
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public string? DegreeLevel { get; set; }

    public long? UniversityType { get; set; }

    public string? ThesisTitle { get; set; }

    public DateTime FromYear { get; set; }

    public DateTime ToYear { get; set; }

    public long? Province { get; set; }

    public long? EducationalInstitution { get; set; }

    public long? FieldOfStudy { get; set; }

    public string? Gpa { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public bool? IsApproved { get; set; }

    public bool? IsActiveYet { get; set; }

    public virtual User User { get; set; } = null!;
}
