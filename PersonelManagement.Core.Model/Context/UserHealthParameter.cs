using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserHealthParameter
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public int HealthParamId { get; set; }

    public string? ParameterValue { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public bool IsOnDuty { get; set; }

    public bool NeedTreatment { get; set; }

    public Guid? FileId { get; set; }

    public string? Description { get; set; }

    public virtual HealthParameter HealthParam { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
