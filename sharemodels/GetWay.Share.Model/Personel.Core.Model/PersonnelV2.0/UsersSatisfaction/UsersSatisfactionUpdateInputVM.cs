
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersSatisfactionUpdateInputVM
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public byte SatisfactionType { get; set; }

    public int OrganizationId { get; set; }
}
