
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class TokenUpdateInputVM
{
    public Guid Id { get; set; }

    public int UserId { get; set; }

    public DateTime IssuDate { get; set; }

    public DateTime ExpireDate { get; set; }

    public string JwtTokenUpdateInputVM { get; set; } = null!;
}
