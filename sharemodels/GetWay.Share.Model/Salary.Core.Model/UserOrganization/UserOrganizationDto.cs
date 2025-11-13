using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class UserOrgDTO
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string CreatedOnDate { get; set; }
        public string LastModifiedOnDate { get; set; }
        public long CreatedByUserId { get; set; }
        public long LastModifiedByUserId { get; set; }
        public string ExpirationDate { get; set; }
        public string? PersonnelCode { get; set; }
        public int? ExtraGrade { get; set; }
        public string ExtraGradeExpiration { get; set; }
        public int? MaximumFloatingGrade { get; set; }
        public long? Salary { get; set; }
        public int? OrganizationScaleId { get; set; }
        public int? JobSimilarityScore { get; set; }
        public int? OrganizationSizeScore { get; set; }
        public int? RemainingLeave { get; set; }
        public string? InsuranceId { get; set; }
        public bool? ReqiredChangePassword { get; set; }
        public int? OrganizationId { get; set; }
    }
}
