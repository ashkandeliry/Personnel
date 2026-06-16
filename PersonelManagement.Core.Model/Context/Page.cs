using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class Page
{
    public long Id { get; set; }

    public long? ParentId { get; set; }

    public string? KeyName { get; set; }

    public string? Name { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }

    public virtual ICollection<Page> InverseParent { get; set; } = new List<Page>();

    public virtual Page? Parent { get; set; }
}
