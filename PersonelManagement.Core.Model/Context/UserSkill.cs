using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserSkill
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public int SkillId { get; set; }

    public byte Level { get; set; }

    public int Grade { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public string? Category { get; set; }

    public bool? IsHardSkill { get; set; }

    public bool? IsSoftSkill { get; set; }

    public virtual Skill Skill { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
