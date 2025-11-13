using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserEducation
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public string? DegreeLevel { get; set; }

    public string? UniversityType { get; set; }

    public string? ThesisTitle { get; set; }

    public DateTime FromYear { get; set; }

    public DateTime ToYear { get; set; }

    public string? Province { get; set; }

    public string? EducationalInstitution { get; set; }

    public string? FieldOfStudy { get; set; }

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

    public virtual User User { get; set; } = null!;
}
