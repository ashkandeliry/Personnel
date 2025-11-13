using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class PositionVM:PagingDto
    {
        public long? Id { get; set; }
        public long? ParentId { get; set; }
        public bool? IsDeleted { get; set; }
        public int? Type { get; set; }
        public long? OrgId { get; set; }
        public long? JobId { get; set; }
        public long? UserId { get; set; }
    }
    public class PagingDto
    {
        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }
    }
    public class PositionParentVM:PagingDto
    {
        public long PositionId { get; set; }
        public bool? IsDeleted { get; set; }
        public int? Type { get; set; }
    }
    public class PositionWithoutParentVM : PagingDto
    {
        public long orgId { get; set; }
    }
    public class PositionDepartmentVM : PagingDto
    {
        public long orgId { get; set; }
        public long userId { get; set; }
    }
    public class PositionAllUperVM : PagingDto
    {
        public long positionId { get; set; }
        public bool? isDeleted { get; set; }
    }

    public class PositionAllLowerVM : PagingDto
    {
        public long positionId { get; set; }
        public bool? isDeleted { get; set; }
        public long? orgId { get; set; }
    }
    public class PositionAllLowerInChartVM : PagingDto
    {
        public long parentId { get; set; }
        public bool? isDeleted { get; set; }
    }

    public class PositionAllLowerByIdVM : PagingDto
    {
        public long positionId { get; set; }
        public bool? isDeleted { get; set; }
        public int? type { get; set; }
        public int? level { get; set; }
    }

    public class PositionAllLowerParamVM : PagingDto
    {
        public bool? isDeleted { get; set; }
    }
    public class PositionAllLowerIdsVM
    {
        public List<long> positionIds { get; set; }
    }
    public class PositionAllLowerByIdParam_Dto
    {
        public PositionAllLowerParamVM? firstParam { get; set; } 
        public PositionAllLowerIdsVM secondParam { get; set; }  
    }
    public class PositionSearchVM : PagingDto
    {
        public long positionId { get; set; }
        public int? type { get; set; }
    }
}
