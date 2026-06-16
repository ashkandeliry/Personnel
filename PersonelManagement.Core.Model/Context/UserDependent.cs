using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserDependent
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Job { get; set; }

    public string? NationalId { get; set; }

    public int? Education { get; set; }

    public string? Mobile { get; set; }

    public string? DateOfBirth { get; set; }

    public int? Relation { get; set; }

    public bool IsDependents { get; set; }

    public bool IsRelatives { get; set; }

    public bool? IsSpouse { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long? CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public string? Description { get; set; }

    public int? RelationType { get; set; }
}
