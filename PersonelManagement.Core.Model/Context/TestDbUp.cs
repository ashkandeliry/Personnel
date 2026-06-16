using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class TestDbUp
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? ColNo2 { get; set; }
}
