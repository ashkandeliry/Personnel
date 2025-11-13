using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using static GetWay.Core.Model.Enums;

namespace GetWay.Share.Model.Personel.Core.Model
{
    //public class GetSatisfactionsVM
    //{
    //    public int? UserId { get; set; }
    //    public int Month { get; set; }
    //    public int Year { get; set; }
    //}
    //public class GetSatisfactionsDTO
    //{
    //    [JsonProperty("Date")]
    //    public DateTime Date { get; set; }
    //    [JsonProperty("Lvl1Count")]
    //    public int Lvl1Count { get; set; }
    //    [JsonProperty("Lvl2Count")]
    //    public int Lvl2Count { get; set; }
    //    [JsonProperty("Lvl3Count")]
    //    public int Lvl3Count { get; set; }
    //    [JsonProperty("Lvl4Count")]
    //    public int Lvl4Count { get; set; }
    //}
    //public class CreateSatisfactionVM
    //{
    //    [JsonProperty("UserId")]
    //    public int UserId { get; set; }
        
    //    [JsonProperty("OrganizationId")]
    //    public int OrganizationId { get; set; }

    //    [JsonProperty("Type")]
    //    public SatisfactionsType Type { get; set; }
    //}
    public class CreateUserOrgVM
    {
        public int UserId { get; set; }

        public int CreatedByUserId { get; set; }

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

    public class UpdateUserOrgVM
    {
        public int Id { get; set; }

        public long UserId { get; set; }

        public int CreatedByUserId { get; set; }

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

    //public class UserOrgDTO
    //{
    //    [JsonProperty("Id")]
    //    public long Id { get; set; }
    //    [JsonProperty("UserId")]
    //    public long UserId { get; set; }
    //    [JsonProperty("CreatedOnDate")]
    //    public string CreatedOnDate { get; set; }
    //    [JsonProperty("LastModifiedOnDate")]
    //    public string LastModifiedOnDate { get; set; }
    //    [JsonProperty("CreatedByUserId")]
    //    public long CreatedByUserId { get; set; }
    //    [JsonProperty("LastModifiedByUserId")]
    //    public long LastModifiedByUserId { get; set; }
    //    [JsonProperty("ExpirationDate")]
    //    public string ExpirationDate { get; set; }
    //    [JsonProperty("PersonnelCode")]
    //    public string? PersonnelCode { get; set; }
    //    [JsonProperty("ExtraGrade")]
    //    public int? ExtraGrade { get; set; }
    //    [JsonProperty("ExtraGradeExpiration")]
    //    public string ExtraGradeExpiration { get; set; }
    //    [JsonProperty("MaximumFloatingGrade")]
    //    public int? MaximumFloatingGrade { get; set; }
    //    [JsonProperty("Salary")]
    //    public long? Salary { get; set; }
    //    [JsonProperty("OrganizationScaleId")]
    //    public int? OrganizationScaleId { get; set; }
    //    [JsonProperty("JobSimilarityScore")]
    //    public int? JobSimilarityScore { get; set; }
    //    [JsonProperty("OrganizationSizeScore")]
    //    public int? OrganizationSizeScore { get; set; }
    //    [JsonProperty("RemainingLeave")]
    //    public int? RemainingLeave { get; set; }
    //    [JsonProperty("InsuranceId")]
    //    public string? InsuranceId { get; set; }
    //    [JsonProperty("ReqiredChangePassword")]
    //    public bool? ReqiredChangePassword { get; set; }
    //    [JsonProperty("OrganizationId")]
    //    public int? OrganizationId { get; set; }

    //public OrganizarionDto Organizarion { get; set; }

    //}

    public class UserOrgListDTO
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

        public int? OrganizationId { get; set; }

        public string OrganizarionName { get; set; }

    }

    public class UserOrgListVM
    {
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }
    }

}
