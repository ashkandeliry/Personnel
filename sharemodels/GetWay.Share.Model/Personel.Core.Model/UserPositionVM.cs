using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateUserPositionVM
    {
        public int PositionId { get; set; }
        public int UserId { get; set; }
    }

    public class UpdateUserPositionVM
    {
        public int Id { get; set; }
        public int PositionId { get; set; }
        public int UserId { get; set; }
    }

    public class UserPositionDto
    {
        public int Id { get; set; }
        public int PositionId { get; set; }
        public int UserId { get; set; }
        public string? PositionName { get; set; }
    }
    public class GetUserPositionByPositionIdDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? JobId { get; set; }
        public string JobName { get; set; }
    }
    public class UserPositionListVM
    {
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }
    }
    public class GetUserPositionByPositionIdVM: MultiLanguageVM
    {
        [JsonProperty("PositionId")]
        public int PositionId { get; set; }
        public int? Page_Index { get; set; }

        public int? Page_Size { get; set; }
    }

    public class UserPositionInputVM: PagingDto
    {
        public long? id { get; set; }
        public long? userId { get; set; }
        public long? orgId { get; set; }
        public long? positionId { get; set; }
        public bool? isDeleted { get; set; }
        public int? type { get; set; }
    }
    public class PositionFirstBossVM
    {
        public long positionId { get; set; }
        public int? type { get; set; }
    }
}
