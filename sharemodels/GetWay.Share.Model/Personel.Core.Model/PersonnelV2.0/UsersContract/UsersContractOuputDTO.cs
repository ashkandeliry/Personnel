
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersContractOuputDTO
{
    public int Id { get; set; }

    public DateTime FromDate { get; set; }
    
    public DateTime ToDate { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string Status { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public bool IsDelete { get; set; }

    public User_On_UsersContractOuputDTO User { get; set; } = null!;

}


public class User_On_UsersContractOuputDTO
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
}
