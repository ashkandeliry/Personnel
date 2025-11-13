
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class UniversityDeleteInputVM
{
    public long Id { get; set; }

    public long TypeId { get; set; }

    public long? PlaceId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime LastModifiedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public int LastModifiedByUserId { get; set; }

    public long? DeleteByUserId { get; set; }

    public DateTime? DeleteOnDate { get; set; }


}
