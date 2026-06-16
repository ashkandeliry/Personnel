using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class SchemaVersion
{
    public int Id { get; set; }

    public string ScriptName { get; set; } = null!;

    public DateTime Applied { get; set; }
}
