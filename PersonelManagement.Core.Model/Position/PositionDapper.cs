using PersonelManagement.Core.Model.Test;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model.Position
{
    public class PositionDapper
    {
        #region Position

        public class PositionAllLowerByIdParam_Dto
        {
            public PositionAllLowerParam_Dto? firstParam { get; set; }
            public PositionAllLowerIds_Dto secondParam { get; set; }
        }

        public class ListTotalCount_Model
        {
            public int totalRecords { get; set; }
        }
        public class Pagination_DTO
        {
            public int? pageSize { get; set; }
            public int? pageIndex { get; set; }
        }
        public class PositionAllLowerParam_Dto : Pagination_DTO
        {
            public bool? isDeleted { get; set; }
        }
        public class PositionAllLowerIds_Dto
        {
            public List<long> positionIds { get; set; }
        }

       

        public class PositionLowerInChart_Dto : Pagination_DTO
        {
            public List<long> positionIds { get; set; }
            public bool? isDeleted { get; set; }
        }
        public class PositionSearch_Dto:Pagination_DTO
        {
            public long positionId { get; set; }
            public int? type { get; set; }
        }
        public class PositionFirstBoss_Dto
        {
            public long positionId { get; set; }
            public int? type { get; set; }
        }
        public class PositionAllLowerById_Dto : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
            public int? level { get; set; }
        }
        public class PositionAllLowerInChart_Dto : Pagination_DTO
        {
            public long parentId { get; set; }
            public bool? isDeleted { get; set; }
        }
        public class PositionAllLower_Dto : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
            public long? orgId { get; set; }
        }
        public class PositionAllUper_Dto : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
        }
        public class PositionDepartment_Dto : Pagination_DTO
        {
            public long orgId { get; set; }
            public long userId { get; set; }
        }
        public class PositionWithoutParent_Dto : Pagination_DTO
        {
            public long orgId { get; set; }
        }
        public class PositionParentUtil_Dto : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
        }
        public class Subsidy_Position_InChartIds_Input_Model
        {
            public List<long> positionIds { get; set; }
        }
        public class Subsidy_Position_InChart_Input_Model : Pagination_DTO
        {
            public bool? isDeleted { get; set; }
        }
        public class Subsidy_Position_Search_Input_Model:Pagination_DTO
        {
            public long positionId { get; set; }
            public int? type { get; set; }
        }
      
        public class Subsidy_Position_AllLowerByPositionId_Input_Model : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
            public int? level { get; set; }
        }
        public class Subsidy_Position_AllLowerInChart_Input_Model : Pagination_DTO
        {
            public long parentId { get; set; }
            public bool? isDeleted { get; set; }
        }
        public class Subsidy_Position_AllLower_Input_Model : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
            public long? orgId { get; set; }
        }
        public class Subsidy_Position_AllUper_Input_Model : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
        }
        public class Subsidy_Position_WithoutParent_Input_Model : Pagination_DTO
        {
            public long orgId { get; set; }
        }
        public class Subsidy_Organization_Department_Input_Model : Pagination_DTO
        {
            public long orgId { get; set; }
            public long userId { get; set; }
        }
        public class Subsidy_Position_ParentUtil_Input_Model : Pagination_DTO
        {
            public long positionId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
        }
        public class Subsidy_Position_List_Input_Model : Pagination_DTO
        {
            public long? id { get; set; }
            public long? parentId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
            public long? orgId { get; set; }
            public long? jobId { get; set; }
            public long? userId { get; set; }
        }
        public class Subsidy_Position_List_Output_DTO
        {
            public int totalCount { get; set; }
            public List<Subsidy_Position_Get_DTO> result { get; set; }
        }

        public class Subsidy_Position_Get_DTO
        {
            public long Id { get; set; }

            public long? ParentId { get; set; }

            public long? OrganizationId { get; set; }

            public long? Type { get; set; }

            public string? Color { get; set; }

            public long? JobId { get; set; }

            public bool? IsCollapse { get; set; }

            public int? PositionType { get; set; }

            public string? Name { get; set; }

            public int? Level { get; set; }

            public bool? IsDeleted { get; set; }

            public string? JobName { get; set; }

            public DateTime CreatedOnDate { get; set; }

            public long CreatedByUserId { get; set; }

            public long? LastModifiedByUserId { get; set; }

            public DateTime? LastModifiedOnDate { get; set; }

            public long? DeletedByUserId { get; set; }

            public DateTime? DeletedOnDate { get; set; }

            public byte RecordStatus { get; set; }

            public bool IsDelete { get; set; }
        }
        public class Subsidy_Position_List_Model
        {
            public int totalCount { get; set; }
            public List<Subsidy_Position_Get_Model> result { get; set; }

        }
        public class Subsidy_Position_Get_Model
        {
            public long Id { get; set; }

            public long? ParentId { get; set; }

            public long? OrganizationId { get; set; }

            public long? Type { get; set; }

            public string? Color { get; set; }

            public long? JobId { get; set; }

            public bool? IsCollapse { get; set; }

            public int? PositionType { get; set; }

            public string? Name { get; set; }

            public int? Level { get; set; }

            public bool? IsDeleted { get; set; }

            public string? JobName { get; set; }

            public DateTime CreatedOnDate { get; set; }

            public long CreatedByUserId { get; set; }

            public long? LastModifiedByUserId { get; set; }

            public DateTime? LastModifiedOnDate { get; set; }

            public long? DeletedByUserId { get; set; }

            public DateTime? DeletedOnDate { get; set; }

            public byte RecordStatus { get; set; }

            public bool IsDelete { get; set; }
        }
        public class Position_DTO : Pagination_DTO
        {
            public long? id { get; set; }
            public long? parentId { get; set; }
            public bool? isDeleted { get; set; }
            public int? type { get; set; }
            public long? orgId { get; set; }
            public long? jobId { get; set; }
            public long? userId { get; set; }
        }
        #endregion
    }
}
