using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class UserOrgDTO
    {
        [JsonProperty("Id")]
        public long Id { get; set; }
        [JsonProperty("UserId")]
        public long UserId { get; set; }
        [JsonProperty("State")]
        public int? State { get; set; }
        [JsonProperty("CreatedOnDate")]
        public string CreatedOnDate { get; set; }
        [JsonProperty("LastModifiedOnDate")]
        public string LastModifiedOnDate { get; set; }
        [JsonProperty("CreatedByUserId")]
        public long CreatedByUserId { get; set; }
        [JsonProperty("LastModifiedByUserId")]
        public long LastModifiedByUserId { get; set; }
        [JsonProperty("ExpirationDate")]
        public string ExpirationDate { get; set; }
        [JsonProperty("PersonnelCode")]
        public string? PersonnelCode { get; set; }
        [JsonProperty("ExtraGrade")]
        public int? ExtraGrade { get; set; }
        [JsonProperty("ExtraGradeExpiration")]
        public string ExtraGradeExpiration { get; set; }
        [JsonProperty("MaximumFloatingGrade")]
        public int? MaximumFloatingGrade { get; set; }
        [JsonProperty("Salary")]
        public long? Salary { get; set; }
        [JsonProperty("OrganizationScaleId")]
        public int? OrganizationScaleId { get; set; }
        [JsonProperty("JobSimilarityScore")]
        public int? JobSimilarityScore { get; set; }
        [JsonProperty("OrganizationSizeScore")]
        public int? OrganizationSizeScore { get; set; }
        [JsonProperty("RemainingLeave")]
        public int? RemainingLeave { get; set; }
        [JsonProperty("InsuranceId")]
        public string? InsuranceId { get; set; }
        [JsonProperty("ReqiredChangePassword")]
        public bool? ReqiredChangePassword { get; set; }
        [JsonProperty("OrganizationId")]
        public int? OrganizationId { get; set; }

        public OrganizarionDto Organizarion { get; set; }

    }
}
