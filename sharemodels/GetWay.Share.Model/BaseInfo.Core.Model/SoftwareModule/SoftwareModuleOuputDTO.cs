using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class SoftwareModuleOuputDTO
{
    public int Id { get; set; }

    public int SoftwareId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
