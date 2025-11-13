using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class WorthinessParameterOuputDTO
{
    public long Id { get; set; }

    public int? TypeId { get; set; }

    public string? Name { get; set; }

    public string? EvaluationMethod { get; set; }
    public string? BehaviorMethod { get; set; }


}
