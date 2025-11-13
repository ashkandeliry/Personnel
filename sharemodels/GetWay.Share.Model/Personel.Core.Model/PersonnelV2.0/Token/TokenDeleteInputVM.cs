
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class TokenDeleteInputVM
{
    public Guid Id { get; set; }

    public int UserId { get; set; }

    public DateTime IssuDate { get; set; }

    public DateTime ExpireDate { get; set; }

    public string JwtTokenDeleteInputVM { get; set; } = null!;

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
