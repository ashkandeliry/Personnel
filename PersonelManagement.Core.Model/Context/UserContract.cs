using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserContract
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public string? Action { get; set; }

    public virtual User User { get; set; } = null!;
}
