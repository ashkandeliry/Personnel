
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersSatisfactionInsertInputVM
{
    public long UserId { get; set; }

    public byte SatisfactionType { get; set; }

    public int OrganizationId { get; set; }
}
