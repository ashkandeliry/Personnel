namespace PersonelManagement.Core.Model;


public class UserRelationShipUpdateInputVM
{
    public long UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? JobTitle { get; set; }
    public string? NationalId { get; set; }
    public int? Education { get; set; }
    public string? Mobile { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int? RelationType { get; set; }
    public int? RelationShip { get; set; }

}

