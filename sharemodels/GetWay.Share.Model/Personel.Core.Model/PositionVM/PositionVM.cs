using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreatePositionVM
    {
        public int? ParrentId { get; set; }

        public int? OrganizationId { get; set; }

        public int? Type { get; set; }

        public string? Color { get; set; }


        public bool? IsCollapse { get; set; }

        public int? JobId { get; set; }

        public int? PositionType { get; set; }

        public string? JobName { get; set; }

        public string? Name { get; set; }

        public int? Level { get; set; }
    }

    public class UpdatePositionVM
    {
        public int Id { get; set; }

        public int? ParrentId { get; set; }

        public int? OrganizationId { get; set; }

        public int? Type { get; set; }

        public string? Color { get; set; }


        public bool? IsCollapse { get; set; }

        public int? JobId { get; set; }

        public int? PositionType { get; set; }

        public string? JobName { get; set; }

        public string? Name { get; set; }

        public int? Level { get; set; }
    }

    public class PositionDto
    {
        public int Id { get; set; }

        public int? ParrentId { get; set; }

        public int? OrganizationId { get; set; }

        public int? Type { get; set; }

        public string? Color { get; set; }

        public string CreatedOnDate { get; set; }

        public string LastModifiedOnDate { get; set; }

        public long CreatedByUserId { get; set; }

        public long LastModifiedByUserId { get; set; }

        public bool? IsCollapse { get; set; }

        public int? JobId { get; set; }

        public int? PositionType { get; set; }

        public string? JobName { get; set; }

        public string? ML_Name { get; set; }

        public int? Level { get; set; }
    }
    public class GetDepartmentsByOrganizationIdPagedListDto
    {
        public string? ML_Name { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int UserPositionCount { get; set; }
    }
    public class PositionDtoForSSO
    {
        [JsonProperty("PositionId")]
        public long PositionId { get; set; }
        [JsonProperty("PositionName")]
        public string PositionName { get; set; }
    }
    public class PositionListVM
    {
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }
    }
    public class GetDepartmentsByOrganizationIdPagedListVM: MultiLanguageVM
    {
        [JsonProperty("OrganizationId")]
        public int OrganizationId { get; set; }
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }
    }
}
