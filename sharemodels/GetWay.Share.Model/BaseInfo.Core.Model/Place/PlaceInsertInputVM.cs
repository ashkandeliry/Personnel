using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class PlaceInsertInputVM
{

    public long? ParentId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public int? Level { get; set; }

}
