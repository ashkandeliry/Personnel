using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class Skill
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int? ParentSkillId { get; set; }

    public byte SkillType { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public string? Logo { get; set; }

    public string? TitleLogo { get; set; }

    public Guid? FileId { get; set; }

    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
}
