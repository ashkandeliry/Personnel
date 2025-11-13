
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class PositionOuputDTO
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public int? OrganizationId { get; set; }

    public int? Type { get; set; }

    public string? Color { get; set; }

    public int? JobId { get; set; }

    public bool? IsCollapse { get; set; }

    public int? PositionOuputDTOType { get; set; }

    public string? Name { get; set; }

    public int? Level { get; set; }

    public bool? IsDeleted { get; set; }

    public string? JobName { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public List<UserInfo_On_PositionOuputDTO> Personnel { get; set; }
}

public class UserInfo_On_PositionOuputDTO
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string DisplayName { get; set; }
}