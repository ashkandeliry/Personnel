
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class FieldOfEducationDeleteInputVM
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Descrription { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime LastModifiedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public int LastModifiedByUserId { get; set; }
}
