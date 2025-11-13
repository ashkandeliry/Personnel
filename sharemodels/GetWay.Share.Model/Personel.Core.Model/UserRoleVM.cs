using HRBoxLibrary.Helper.Models;
using GetWay.Share.Model.Personel.Core.Model;

namespace GetWay.Core.Model
{
    public class CreateUserRoleVM
    {
        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

        public int? CreatedByUserId { get; set; }

        public long UserId { get; set; }

        public int RoleId { get; set; }
        
        public int OrgId { get; set; }
    }
    
    public class UpdateUserRoleVM
    {
        public long UserRoleId { get; set; }

        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

        public int? CreatedByUserId { get; set; }

        public long UserId { get; set; }

        public int OrgId { get; set; }

        public int RoleId { get; set; }
    }

    public class UserRoleData
    {
        public int UserRoleId { get; set; }

        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

        public long? CreatedByUserId { get; set; }

        public string CreatedOnDate { get; set; }

        public long? LastModifiedByUserId { get; set; }

        public string LastModifiedOnDate { get; set; }

        public long UserId { get; set; }

        public int RoleId { get; set; }

        public int OrgId { get; set; }


        public RoleDto Role { get; set; } = null!;
    }
    public class UserOrganRoleDto
    {
        public string RoleName { get; set; }

        public string? Description { get; set; }

        public long UserRoleId { get; set; }

        public long UserId { get; set; }

        public int RoleId { get; set; }

        public int OrgId { get; set; }
    }
    public class UserRoleListDTO
    {
        public long UserRoleId { get; set; }

        public string ExpiryDate { get; set; }

        public bool? IsTrialUsed { get; set; }

        public string EffectiveDate { get; set; }

        public long? CreatedByUserId { get; set; }

        public string CreatedOnDate { get; set; }

        public long? LastModifiedByUserId { get; set; }

        public string LastModifiedOnDate { get; set; }

        public long UserId { get; set; }

        public int RoleId { get; set; }

        public int OrgId { get; set; }

        public string RoleName { get; set; } = null!;
    }


    public class UserRoleListVM
    {
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }

    }


}
