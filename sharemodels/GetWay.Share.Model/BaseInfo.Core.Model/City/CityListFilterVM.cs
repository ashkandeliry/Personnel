using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class CityListFilterVM
{
    public string? Name { get; set; }
    public long? ProvinceId { get; set; }
    public long? CityId { get; set; }
}
