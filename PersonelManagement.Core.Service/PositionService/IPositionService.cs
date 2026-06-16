using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;

using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Core.Service
{
	public interface IPositionService : IService<Position,PositionInsertInputVM,BoolResult,PositionUpdateInputVM,BoolResult,object,BoolResult,object,PositionOuputDTO,PositionListFilterVM,PositionOuputDTO>
	{
        public Task<ServiceResult<Position_List_Output_DTO>> GetByParams(PositionGetByParam_DTO model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetParentsByParams(PositionParentUtil_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetPositionsWithoutValidParent(PositionWithoutParent_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetOrganizationDepartmentByParams(PositionDepartment_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetAllUperByPositionIdParams(PositionAllUper_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetPositionAndDescendants(PositionAllLower_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetPositionDescendantsByParentId(PositionAllLowerInChart_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetDescendantsByPositionId(PositionAllLowerById_Dto model);
        public Task<ServiceResult<Position_List_Output_DTO>> GetDescendantsByPositionIds(PositionAllLowerParamDto model, PositionAllLowerIdsDto idsModel);
        public Task<ServiceResult<Position_List_Output_DTO>> SearchPositionsParentsUtil(PositionSearchDto model);
        public Task<BoolResult> CreateAsync(PositionInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, PositionUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<PositionOuputDTO> GetAsync(int id, CancellationToken cancellationToken);
        public Task<List<UsersListDto>> GetPersonnelBySection(PersonnelBySectionSplitor type, CancellationToken cancellationToken);
        public Task<long> PositioPeronnelCountAsync(long type, CancellationToken cancellationToken);
        public Task<PositionOuputDTO> UserOganizationDepartmentPersonnelAsync(long id, CancellationToken cancellationToken);
        public Task<Position_List_Output_DTO> GetByIds(PositionGetByIds_Dto model,CancellationToken cancellationToken);


        public Task<List<SmallUserDto>> GetDisplayNameOrRoleName(string DisplayNameOrRoleName,int PageIndex, int PageSize , CancellationToken cancellationToken);//ToDo
        public Task<List<Position>> GetDepartments(int positionId, CancellationToken cancellationToken);///ToDo
    }
}

