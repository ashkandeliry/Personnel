
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class DocumentOuputDTO
{
    public int Id { get; set; }

    public DocumentType_On_DocumentOuputDTO Type { get; set; }

    public Guid FileId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }
    public DateTime? LastModifiedOnDate { get; set; }
}
public class DocumentType_On_DocumentOuputDTO
{
    public long Id { get; set; }
    public int Code { get; set; }
    public string Title { get; set; }
}
