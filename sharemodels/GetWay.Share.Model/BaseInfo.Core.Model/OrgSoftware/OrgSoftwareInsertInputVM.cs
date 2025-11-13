using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class OrgSoftwareInsertInputVM
{

    public long? OrganizationId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
