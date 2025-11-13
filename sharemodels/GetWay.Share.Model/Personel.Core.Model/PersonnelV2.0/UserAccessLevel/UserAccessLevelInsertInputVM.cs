
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserAccessLevelInsertInputVM
{
    public byte? LevelType { get; set; }

    public int UserOrganizationId { get; set; }


}
