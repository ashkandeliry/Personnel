using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class Token
{
    public Guid Id { get; set; }

    public long UserId { get; set; }

    public DateTime IssuDate { get; set; }

    public DateTime ExpireDate { get; set; }

    public string Jwttoken { get; set; } = null!;

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
