using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class HealthParameter
{
    public int Id { get; set; }

    public int? ParrentId { get; set; }

    public string? Title { get; set; }

    public int? OrganizationId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public virtual Organization? Organization { get; set; }

    public virtual ICollection<UserHealthParameter> UserHealthParameters { get; set; } = new List<UserHealthParameter>();
}
