using System;
using System.Collections.Generic;

namespace BaseInfo.Core.Model;

public class CourseOuputDTO
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Comment { get; set; }

    public int? Duration { get; set; }

    public int? Level { get; set; }

    public string? InstitutionName { get; set; }
    public int? CourseYear { get; set; }

    public int? CourseMonth { get; set; }

    public long? CourseTypeId { get; set; }

    public string? Description { get; set; }


}
