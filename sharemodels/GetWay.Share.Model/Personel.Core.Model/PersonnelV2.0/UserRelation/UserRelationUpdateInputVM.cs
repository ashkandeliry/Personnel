
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserRelationUpdateInputVM
{
    public long UserIdFirstSide { get; set; }

    public long UserIdSecondSide { get; set; }

    public byte RelationType { get; set; }
}
