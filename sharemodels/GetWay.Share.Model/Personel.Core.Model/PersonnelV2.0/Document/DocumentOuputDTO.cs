
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class DocumentOuputDTO
{
    public int Id { get; set; }

    public DocumentType_On_DocumentOuputDTO Type { get; set; }

    public UserInfo_On_DocumentOuputDTO User { get; set; }

    public Guid FileId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
public class DocumentType_On_DocumentOuputDTO
{
    public long Id { get; set; }
    public int Code { get; set; }
    public string Title { get; set; }
}
public class UserInfo_On_DocumentOuputDTO
{
    public long UserId { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }

}
