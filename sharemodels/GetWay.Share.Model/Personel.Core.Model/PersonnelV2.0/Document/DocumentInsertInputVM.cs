
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class DocumentInsertInputVM
{
    public long DocumentTypeId { get; set; }
    public long UserId { get; set; }

    public Guid FileId { get; set; }

}
