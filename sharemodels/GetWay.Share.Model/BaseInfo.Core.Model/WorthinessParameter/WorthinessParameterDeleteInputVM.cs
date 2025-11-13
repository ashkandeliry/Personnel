
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class WorthinessParameterDeleteInputVM
{
    public int Id { get; set; }

    public int? TypeId { get; set; }

    public string? Name { get; set; }

    public string? EvaluationMethod { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public DateTime LastModifiedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public int LastModifiedByUserId { get; set; }

    public string? BehaviorMethod { get; set; }
}
