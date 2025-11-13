
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersSatisfactionsLogUpdateInputVM
{
    public long Id { get; set; }

    public long RecordId { get; set; }

    public long UserId { get; set; }

    public byte SatisfactionType { get; set; }

    public int OrganizationId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
