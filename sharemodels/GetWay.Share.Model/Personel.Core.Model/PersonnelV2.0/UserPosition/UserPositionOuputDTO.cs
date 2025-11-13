
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserPositionOuputDTO
{
    public int Id { get; set; }

    public User_On_UserPositionOuputDTO User { get; set; }

    public Position_On_UserPositionOuputDTO Position { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }


}
public class Position_On_UserPositionOuputDTO
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public required string JobName { get; set; }
}

public class User_On_UserPositionOuputDTO
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public long UserId { get; set; }
}