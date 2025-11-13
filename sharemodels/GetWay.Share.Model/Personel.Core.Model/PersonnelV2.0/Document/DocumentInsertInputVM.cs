
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class DocumentInsertInputVM
{
    public int DocumentTypeId { get; set; }

    public Guid FileId { get; set; }

    public long UserId { get; set; }

}
