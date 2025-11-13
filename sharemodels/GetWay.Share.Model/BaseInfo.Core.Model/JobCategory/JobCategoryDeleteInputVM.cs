
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class JobCategoryDeleteInputVM
{
    public long Id { get; set; }

    public long? ParentId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime LastModifiedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long LastModifiedByUserId { get; set; }

    public long? DeleteByUserId { get; set; }

    public DateTime? DeleteOnDate { get; set; }
}
