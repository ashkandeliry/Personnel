using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.CommonModels;

namespace PersonelManagement.Core.Model.User
{
    public class UserDapper
    {
        public class Subsidy_UserInfo_Input_Model : PaginationVM
        {
            //public List<GetPersonnelInfoForSalaryFiltersDTO> filters2 { get; set; }
            public string filters { get; set; }
        }


        public class Subsidy_UserInfo_List_Model
        {
            public int totalCount { get; set; }
            public List<Subsidy_UserInfo_Get_Model> result { get; set; }
        }
        public class Subsidy_UserInfo_Get_Model
        {
            public long UserId { get; set; }
            public string UserName { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime CreatedOnDate { get; set; }
            public int TotalCount { get; set; }

            public long JobId { get; set; }
            public string JobTitle { get; set; }
            public long OrganizationId { get; set; }
            public string OrganizationTitle { get; set; }
            public long PositionId { get; set; }
            public string PositionTitle { get; set; }
            public List<UserJob> UserJobs { get; set; }
            public List<PersonelManagement.Core.Model.Context.UserPosition> UserPositions { get; set; }
            public List<PersonelManagement.Core.Model.Context.UserOrganization> UserOrganizations { get; set; }
        }
        public class Subsidy_User_List_Model
        {
            public int totalCount { get; set; }
            public List<Subsidy_User_Get_Model> result { get; set; }

        }
        public class Subsidy_User_Input_Model : PaginationVM
        {
            public long positionId { get; set; }
            public int? type { get; set; }
            public int? level { get; set; }
            public bool? IsDeleted { get; set; }
        }
        public class Filter_User_Model
        {
            public long? userId { get; set; }
            public string? userName { get; set; }
            public string? password { get; set; }
            public string? displayName { get; set; }
            public string? email { get; set; }
            public string? mobile { get; set; }
            public string? nationalCode { get; set; }
            public long? orgId { get; set; }
            public string? displayOrRoleName { get; set; }
            public string? personelCode { get; set; }
            public int? jobId { get; set; }
            public int pageSize { get; set; }
            public int pageIndex { get; set; }
        }
        public class Search_User_List_Model
        {
            public int totalCount { get; set; }
            public List<Search_User_Model> result { get; set; }

        }

        public class Search_User_Model
        {
            public long UserId { get; set; }
            public string Username { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public bool IsSuperUser { get; set; }
            public string DisplayName { get; set; }
            public string NationalCode { get; set; }
            public int Gender { get; set; }
            public DateTime BirthDate { get; set; }
            public int PanelStatus { get; set; }
            public string FatherName { get; set; }
            public int UserType { get; set; }
            public bool IsForeign { get; set; }
            public string Tell { get; set; }
            public string Mobile { get; set; }
            public string Email { get; set; }
            public int MaritalStatusId { get; set; }
            public int MilitaryStatusId { get; set; }
            public bool RequiredChangePassword { get; set; }
            public string Password { get; set; }
            public Guid PasswordResetToken { get; set; }
            public DateTime PasswordExpiration { get; set; }
            public DateTime CreatedOnDate { get; set; }
            public long CreatedByUserId { get; set; }
            public long? LastModifiedByUserId { get; set; }
            public DateTime? LastModifiedOnDate { get; set; }
            public long? DeletedByUserId { get; set; }
            public DateTime? DeletedOnDate { get; set; }
            public long? DefaultOrganizationId { get; set; }
            public int? PersonnelCode { get; set; }
            public string JobName { get; set; }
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
