
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserAccessLevelsLogDeleteInputVM
{
    public int Id { get; set; }

    public int RecordId { get; set; }

    public byte? LevelType { get; set; }

    public int UserOrganizationId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }
}
