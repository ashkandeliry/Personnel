namespace PersonelManagement.Core.Model;


public class UserRelationShipOutputDTO
{
    public  long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? JobTitle { get; set; }
    public string? NationalId { get; set; }
    public int? Education { get; set; }
    public string? EducationName{ get; set; }
    public string? Mobile { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int? RelationType { get; set; }
    public string? RelationTypeName { get; set; }
    public int? RelationShip { get; set; }
    public string? RelationShipName { get; set; }
    public bool IsDelete { get; set; }
    //public DateTime? CreatedOnDate { get; set; }
    //public long CreatedByUserId { get; set; }
    //public long? LastModifiedByUserId { get; set; }
    //public DateTime? LastModifiedOnDate { get; set; }
    //public DateTime? DeletedOnDate { get; set; }
    //public long? DeletedByUserId { get; set; }

    //public byte? RecordStatus { get; set; }

}

