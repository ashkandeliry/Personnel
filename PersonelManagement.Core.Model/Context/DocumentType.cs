using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class DocumentType
{
    public long Id { get; set; }

    public string Title { get; set; } = null!;

    public int Code { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
