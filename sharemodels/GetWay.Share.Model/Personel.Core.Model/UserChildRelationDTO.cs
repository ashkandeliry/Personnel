using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class UserChildRelationDTO
    {
        public long UserId { get; set; }

        public string Username { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public bool IsSuperUser { get; set; }

        public string? Email { get; set; }

        public string DisplayName { get; set; } = null!;

        public bool UpdatePassword { get; set; }

        public string? LastIpaddress { get; set; }

        public bool IsDeleted { get; set; }

        public long? CreatedByUserId { get; set; }

        public long? LastModifiedByUserId { get; set; }

        public int? MaritalStatus { get; set; }

        public DateTime? BirthDate { get; set; }

        public Guid? PasswordResetToken { get; set; }

        public string PasswordResetExpiration { get; set; }
        
        public List<UserChildRelationDTO> Children { get; set; }
    }
}
