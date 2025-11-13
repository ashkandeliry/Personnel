using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class UniversityOuputDTO
{
    public long Id { get; set; }

    public long TypeId { get; set; }

    public long? PlaceId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Address { get; set; }


}
