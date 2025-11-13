using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserRelationsLog
{
    public long Id { get; set; }

    public long RecordId { get; set; }

    public long UserIdFirstSide { get; set; }

    public long UserIdSecondSide { get; set; }

    public byte RelationType { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }
}
