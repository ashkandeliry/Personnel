using PersonelManagement.Core.Model.Models.CommonModels;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;

namespace PersonelManagement.Core.Model.UserOrganization
{
    public class UserOrganizationDapper
    {
        public class Subsidy_UserOrganization_List_Model
        {
            public int totalCount { get; set; }
            public List<Subsidy_UserOrganization_Get_Model> result { get; set; }
        }

        public class Subsidy_UserOrganization_Get_Model
        {
            public long? Id { get; set; }
            public long UserId { get; set; }
            public long? OrganizationId { get; set; }
            public DateTime? ExpirationDate { get; set; }
            public int? ExtraGrade { get; set; }
            public DateTime? ExtraGradeExpiration { get; set; }
            public int? MaximumFloatingGrade { get; set; }
            public int? OrganizationScaleId { get; set; }
            public int? JobSimilarityScore { get; set; }
            public int? OrganizationSizeScore { get; set; }
            public int? RemainingLeave { get; set; }
            public string? InsuranceId { get; set; }
            public bool? IsAdmin { get; set; }
            public long? DefaultOrganizationId { get; set; }
            public int PersonnelCode { get; set; }
            public DateTime CreatedOnDate { get; set; }
            public long CreatedByUserId { get; set; }
            public long LastModifiedByUserId { get; set; }
            public DateTime LastModifiedOnDate { get; set; }
            public DateTime? DeletedOnDate { get; set; }
            public long? DeletedByUserId { get; set; }
            public int? RecordStatus { get; set; }
            public bool? IsDelete { get; set; }
            public string? DisplayName { get; set; }
        }

        public class Subsidy_UserOrganization_List_Input_Model : PaginationVM
        {
            public long? id { get; set; }
            public long? userId { get; set; }
            public long? orgId { get; set; }
            public string? displayName { get; set; }
            public int? personnelCode { get; set; }
            public bool? isAdmin { get; set; }
            public bool? isSuperUser { get; set; }
            public string? nationalCode { get; set; }
            public string? mobile { get; set; }
            public string? tell { get; set; }
        }

        public class Subsidy_UserOrganization_List_Output_DTO
        {
            public int totalCount { get; set; }
            public List<Subsidy_UserOrganization_Get_DTO> result { get; set; }
        }

        public class Subsidy_UserOrganization_Get_DTO
        {
            public long? Id { get; set; }
            public long UserId { get; set; }
            public long? OrganizationId { get; set; }
            public DateTime? ExpirationDate { get; set; }
            public int? ExtraGrade { get; set; }
            public DateTime? ExtraGradeExpiration { get; set; }
            public int? MaximumFloatingGrade { get; set; }
            public int? OrganizationScaleId { get; set; }
            public int? JobSimilarityScore { get; set; }
            public int? OrganizationSizeScore { get; set; }
            public int? RemainingLeave { get; set; }
            public string? InsuranceId { get; set; }
            public bool? IsAdmin { get; set; }
            public long? DefaultOrganizationId { get; set; }
            public int PersonnelCode { get; set; }
            public DateTime CreatedOnDate { get; set; }
            public long CreatedByUserId { get; set; }
            public long LastModifiedByUserId { get; set; }
            public DateTime LastModifiedOnDate { get; set; }
            public DateTime? DeletedOnDate { get; set; }
            public long? DeletedByUserId { get; set; }
            public int? RecordStatus { get; set; }
            public bool? IsDelete { get; set; }
            public string? DisplayName { get; set; }
        }
        public class UserOrganization_Dto: PaginationVM
        {
            public long? id { get; set; }
            public long? userId { get; set; }
            public long? orgId { get; set; }
            public string? displayName { get; set; }
            public int? personnelCode { get; set; }
            public bool? isAdmin { get; set; }
            public bool? isSuperUser { get; set; }
            public string? nationalCode { get; set; }
            public string? mobile { get; set; }
            public string? tell { get; set; }
        }
    }
}
