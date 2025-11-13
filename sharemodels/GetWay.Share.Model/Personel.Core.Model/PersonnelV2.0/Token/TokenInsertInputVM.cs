
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class TokenInsertInputVM
{
    public int UserId { get; set; }

    public DateTime IssuDate { get; set; }

    public DateTime ExpireDate { get; set; }

    public string JwtTokenInsertInputVM { get; set; } = null!;

}
