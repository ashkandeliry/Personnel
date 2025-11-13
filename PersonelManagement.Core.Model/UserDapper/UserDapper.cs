using PersonelManagement.Core.Model.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static PersonelManagement.Core.Model.Position.PositionDapper;

namespace PersonelManagement.Core.Model.User
{
    public class UserDapper
    {
        public class Subsidy_User_List_Model
        {
            public int totalCount { get; set; }
            public List<Subsidy_User_Get_Model> result { get; set; }

        }
        public class Subsidy_User_Input_Model: Pagination_DTO
        {
            public long positionId { get; set; }
            public int? type { get; set; }
            public int? level { get; set; }
            public bool? IsDeleted { get; set; }
        }
        public class Subsidy_User_Get_Model
        {
            public long UserId { get; set; }

            public string Username { get; set; } = null!;

            public string FirstName { get; set; } = null!;

            public string LastName { get; set; } = null!;

            public bool IsSuperUser { get; set; }

            public string DisplayName { get; set; } = null!;

            public string? NationalCode { get; set; }

            public int? Gender { get; set; }

            public DateTime? BirthDate { get; set; }

            public int? PanelStatus { get; set; }

            public string? FatherName { get; set; }

            public int? UserType { get; set; }

            public bool? IsForeign { get; set; }

            public string? Tell { get; set; }

            public string? Mobile { get; set; }

            public string? Email { get; set; }

            public int? MaritalStatusId { get; set; }

            public int? MilitaryStatusId { get; set; }

            public bool? RequiredChangePassword { get; set; }

            public string? Password { get; set; }

            public Guid? PasswordResetToken { get; set; }

            public DateTime? PasswordExpiration { get; set; }

            public DateTime CreatedOnDate { get; set; }

            public long CreatedByUserId { get; set; }

            public long? LastModifiedByUserId { get; set; }

            public DateTime? LastModifiedOnDate { get; set; }

            public long? DeletedByUserId { get; set; }

            public DateTime? DeletedOnDate { get; set; }

            public byte RecordStatus { get; set; }

            public bool IsDelete { get; set; }

            public long? DefaultOrganizationId { get; set; }
        }
    }
}
