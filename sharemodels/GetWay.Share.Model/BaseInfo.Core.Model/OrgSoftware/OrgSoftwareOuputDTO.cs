using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class OrgSoftwareOuputDTO
{
    public long Id { get; set; }

    public long? OrganizationId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
