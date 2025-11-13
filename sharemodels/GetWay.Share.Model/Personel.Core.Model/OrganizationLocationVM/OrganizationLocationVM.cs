using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateOrganizationLocationVM
    {
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        [JsonProperty("AttachmentId")]
        public Guid? AttachmentId { get; set; }
        [JsonProperty("Title")]
        public string Title { get; set; }
        [JsonProperty("Url")]
        public string Url { get; set; }
        [JsonProperty("CityId")]
        public int CityId { get; set; }
        [JsonProperty("ManagerName")]
        public string ManagerName { get; set; }
        [JsonProperty("Address")]
        public string Address { get; set; }
        [JsonProperty("Description")]
        public string Description { get; set; }
        [JsonProperty("Lat")]
        public string Lat { get; set; }
        [JsonProperty("Lang")]
        public string Lang { get; set; }
    }
    
    
    public class UpdateOrganizationLocationVM
    {
        [JsonProperty("Id")]
        public int Id { get; set; }
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        [JsonProperty("AttachmentId")]
        public Guid? AttachmentId { get; set; }
        [JsonProperty("Title")]
        public string Title { get; set; }
        [JsonProperty("Url")]
        public string Url { get; set; }
        [JsonProperty("CityId")]
        public int CityId { get; set; }
        [JsonProperty("ManagerName")]
        public string ManagerName { get; set; }
        [JsonProperty("Address")]
        public string Address { get; set; }
        [JsonProperty("Description")]
        public string Description { get; set; }
        [JsonProperty("Lat")]
        public string Lat { get; set; }
        [JsonProperty("Lang")]
        public string Lang { get; set; }
    }
    
    public class ListOrganizationLocationVM
    {
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        [JsonProperty("PageSize")]
        public int? PageSize { get; set; }
        [JsonProperty("PageIndex")]
        public int? PageIndex { get; set; }
    }
    public class GetOrganizationLocationVM
    {
        [JsonProperty("Id")]
        public int Id { get; set; }
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        [JsonProperty("AttachmentId")]
        public Guid? AttachmentId { get; set; }
        [JsonProperty("Title")]
        public string Title { get; set; }
        [JsonProperty("Url")]
        public string Url { get; set; }
        [JsonProperty("CityId")]
        public int? CityId { get; set; }
        [JsonProperty("ProvinceId")]
        public int? ProvinceId { get; set; }
        [JsonProperty("ManagerName")]
        public string ManagerName { get; set; }
        [JsonProperty("Address")]
        public string Address { get; set; }
        [JsonProperty("Description")]
        public string Description { get; set; }
        [JsonProperty("Lat")]
        public string Lat { get; set; }
        [JsonProperty("Lang")]
        public string Lang { get; set; }
    }
}
