using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PersonelManagement.Core.Model.Position.PositionDapper;

namespace PersonelManagement.Core.Model.UserPosition
{
    public class UserPositionDapper
    {
        #region
        public class Subsidy_Position_FirstBoss_Input_Model
        {
            public long positionId { get; set; }
            public int? type { get; set; }
        }
        public class Subsidy_Position_Get_FirstBoss_Model
        {
            public long UserId { get; set; }
        }
        public class Subsidy_UserPosition_Id_Model
        {
            public int totalCount { get; set; }
            public List<long> result { get; set; }

        }
        public class Subsidy_UserPosition_Id_InChart:Pagination_DTO
        {
           public long userId { get; set; }
        }
        public class Subsidy_UserPosition_InChart:Pagination_DTO
        {
           public long userId { get; set; }
           public bool IsDelete {  get; set; }
        }
        public class Subsidy_UserPosition_List_Model
        {
            public int totalCount { get; set; }
            public List<Subsidy_UserPosition_Get_Model> result { get; set; }

        }
        public class Subsidy_UserPosition_Get_Model
        {
            public long Id { get; set; }
            public long UserId { get; set; }
            public long PositionId { get; set; }
            public DateTime CreatedOnDate { get; set; }
            public long CreatedByUserId { get; set; }
            public long LastModifiedByUserId { get; set; }
            public DateTime LastModifiedOnDate { get; set; }
            public long DeletedByUserId { get; set; }
            public DateTime DeletedOnDate { get; set; }
            public byte RecordStatus { get; set; }
            public bool IsDelete { get; set; }
            public string? Name {  get; set; }  
        }
        public class Subsidy_UserPosition_List_Input_Model : Pagination_DTO
        {
            public long? id { get; set; }
            public long? userId { get; set; }
            public long? orgId { get; set; }
            public long? positionId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
        }
        public class Subsidy_UserPosition_List_Output_DTO
        {
            public int totalCount { get; set; }
            public List<Subsidy_UserPosition_Get_DTO> result { get; set; }
        }
        public class Subsidy_UserPosition_Get_DTO
        {
            public long Id { get; set; }
            public long UserId { get; set; }
            public long PositionId { get; set; }
            public DateTime CreatedOnDate { get; set; }
            public long CreatedByUserId { get; set; }
            public long LastModifiedByUserId { get; set; }
            public DateTime LastModifiedOnDate { get; set; }
            public long DeletedByUserId { get; set; }
            public DateTime DeletedOnDate { get; set; }
            public byte RecordStatus { get; set; }
            public bool IsDelete { get; set; }
            public string? Name { get; set; }
        }
        public class UserPosition_DTO : Pagination_DTO
        {
            public long? id {  get; set; }
            public long? userId { get; set; }
            public long? orgId { get; set; }
            public long? positionId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
        }
        #endregion

    }
}
