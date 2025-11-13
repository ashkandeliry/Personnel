using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateRoleVM
    {
        public int? PortalId { get; set; }

        public string RoleName { get; set; } = null!;

        public string? Description { get; set; }

        public decimal? ServiceFee { get; set; }

        public string? BillingFrequency { get; set; }

        public int? TrialPeriod { get; set; }

        public string? TrialFrequency { get; set; }

        public int? BillingPeriod { get; set; }

        public decimal? TrialFee { get; set; }

        public bool IsPublic { get; set; }

        public bool AutoAssignment { get; set; }

        public int? RoleGroupId { get; set; }

        public string? Rsvpcode { get; set; }

        public string? IconFile { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int SecurityMode { get; set; }

        public bool IsSystemRole { get; set; }

        public int RoleBaseInfoId { get; set; }

        public byte Status { get; set; }
    }
    
    public class UpdateRoleVM
    {
        public int RoleId { get; set; }

        public int? PortalId { get; set; }

        public string RoleName { get; set; } = null!;

        public string? Description { get; set; }

        public decimal? ServiceFee { get; set; }

        public string? BillingFrequency { get; set; }

        public int? TrialPeriod { get; set; }

        public string? TrialFrequency { get; set; }

        public int? BillingPeriod { get; set; }

        public decimal? TrialFee { get; set; }

        public bool IsPublic { get; set; }

        public bool AutoAssignment { get; set; }

        public int? RoleGroupId { get; set; }

        public string? Rsvpcode { get; set; }

        public string? IconFile { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int SecurityMode { get; set; }

        public bool IsSystemRole { get; set; }

        public int RoleBaseInfoId { get; set; }

        public byte Status { get; set; }
    }
    
    public class RoleDto
    {
        public int RoleId { get; set; }

        public int? PortalId { get; set; }

        public string ML_RoleName { get; set; } = null!;

        public string? ML_Description { get; set; }

        public decimal? ServiceFee { get; set; }

        public string? BillingFrequency { get; set; }

        public int? TrialPeriod { get; set; }

        public string? TrialFrequency { get; set; }

        public int? BillingPeriod { get; set; }

        public decimal? TrialFee { get; set; }

        public bool IsPublic { get; set; }

        public bool AutoAssignment { get; set; }

        public int? RoleGroupId { get; set; }

        public string? Rsvpcode { get; set; }

        public string? IconFile { get; set; }

        public long? CreatedByUserId { get; set; }

        public DateTime? CreatedOnDate { get; set; }

        public long? LastModifiedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int SecurityMode { get; set; }

        public bool IsSystemRole { get; set; }

        public int RoleBaseInfoId { get; set; }

        public byte Status { get; set; }
    }
    public class RoleDtoForSSO
    {

        [JsonProperty("RoleId")] 
        public int RoleId { get; set; }
        [JsonProperty("RoleName")]
        public string RoleName { get; set; }
        [JsonProperty("Description")]
        public string? Description { get; set; }
    }
    public class RoleListVM
    {
        public int? Page_Index { get; set; }
        
        public int? Page_Size { get; set; }

        public string RoleName { get; set; } = null!;

    }

}
