using GetWay.Core.Model;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Test;
using Service.Core.Service;
using static PersonelManagement.Core.Model.Position.PositionDapper;
namespace PersonelManagement.Core.Service
{
	public interface IPositionService : IService<Position,PositionInsertInputVM,BoolResult,PositionUpdateInputVM,BoolResult,object,BoolResult,object,PositionOuputDTO,PositionListFilterVM,PositionOuputDTO>
	{
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetByParams(Position_DTO model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetParentsByParams(PositionParentUtil_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetByWithoutParentParams(PositionWithoutParent_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetOrganizationDepartmentByParams(PositionDepartment_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllUperByPositionIdParams(PositionAllUper_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerPositionsByParams(PositionAllLower_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerPositionsInChartParams(PositionAllLowerInChart_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerByPositionIdParams(PositionAllLowerById_Dto model);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerInChartByPositionIdsParams(PositionAllLowerParam_Dto model, PositionAllLowerIds_Dto idsModel);
        public Task<ServiceResult<Subsidy_Position_List_Output_DTO>> SearchPositionsParentsUtil(PositionSearch_Dto model);
        public Task<BoolResult> CreateAsync(PositionInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, PositionUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PositionOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<long> PositioPeronnelCountAsync(long type, CancellationToken cancellationToken);
        public Task<PositionOuputDTO> UserOganizationDepartmentPersonnelAsync(long id, CancellationToken cancellationToken);


        public Task<List<SmallUserDto>> GetDisplayNameOrRoleName(string DisplayNameOrRoleName,int PageIndex, int PageSize , CancellationToken cancellationToken);//ToDo
        public Task<List<Position>> GetDepartments(long positionId, CancellationToken cancellationToken);///ToDo
    }
}

