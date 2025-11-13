
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserAccessLevelOuputDTO
{
    public long Id { get; set; }

    public byte? LevelType { get; set; }

    public int UserOrganizationId { get; set; }

    public UserInfo_On_UserAccessLevelOuputDTO UserInfo { get; set; }
    public Organization_On_UserAccessLevelOuputDTO Organization { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

}

public class Organization_On_UserAccessLevelOuputDTO
{
    public long Id { get; set; }
    public string? Name { get; set; }
}
public class UserInfo_On_UserAccessLevelOuputDTO
{
    public long UserId { get; set; }

    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
}