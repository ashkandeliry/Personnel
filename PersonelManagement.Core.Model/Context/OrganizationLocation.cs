using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class OrganizationLocation
{
    public long Id { get; set; }

    public int OrganizationId { get; set; }

    public Guid? AttachmentId { get; set; }

    public string Title { get; set; } = null!;

    public string? Url { get; set; }

    public int? CityId { get; set; }

    public string? ManagerName { get; set; }

    public string? Address { get; set; }

    public string? Description { get; set; }

    public string? Lat { get; set; }

    public string? Lang { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public bool? IsItVisible { get; set; }

    public int? Province { get; set; }

    public virtual Organization Organization { get; set; } = null!;
}
