
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class AssetRoleOuputDTO
{
    public int RoleId { get; set; }

    public AssetType_On_AssetRoleOuputDTO Type { get; set; }

    public int AssetId { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public int CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

}

public class AssetType_On_AssetRoleOuputDTO
{
    public long Id { get; set; }
    public string Name { get; set; }
}
