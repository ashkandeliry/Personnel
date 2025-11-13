
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class OrgSoftwareDeleteInputVM
{
    public int Id { get; set; }

    public int? OrganizationId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime LastModifiedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public int LastModifiedByUserId { get; set; }
}
