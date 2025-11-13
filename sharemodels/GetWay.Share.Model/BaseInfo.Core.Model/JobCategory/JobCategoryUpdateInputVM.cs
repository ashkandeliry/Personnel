using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class JobCategoryUpdateInputVM
{

    public long? ParentId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
