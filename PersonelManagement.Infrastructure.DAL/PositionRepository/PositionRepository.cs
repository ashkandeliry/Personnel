using Dapper;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using System.Data;



namespace PersonelManagement.Infrastructure.DAL
{
    public class PositionRepository : Repository<Position>, IPositionRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestInfo _requestInfo;
        private readonly IAssetPermissionRepository _assetPermissionRepository;

        public PositionRepository(PersonnelDbv20Context dbContext, IUnitOfWork unitOfWork, IRequestInfo requestInfo, IAssetPermissionRepository assetPermissionRepository) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
            _requestInfo = requestInfo;
            _assetPermissionRepository = assetPermissionRepository;
        }
        public async Task<SPResult<Position_List_Model>> GetAllLowerPositionsByPositionIdParams(Position_AllLowerByPositionId_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsByPositionIdParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetByParam(Position_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetPositionByParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetParentUtilByParam(Position_ParentUtil_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetParentsUtilByParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetPositionsWithoutValidParent(Position_WithoutParent_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetPositionsByWithoutParentParams]", model).ConfigureAwait(false);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetOrganizationDepartmentByParams(Organization_Department_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetOrganizationDepartmentByParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetAllUperByPositionIdParams(Position_AllUper_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllUperPositionByPositionIdParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetPositionAndDescendants(Position_AllLower_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetPositionDescendantsByParentId(Position_AllLowerInChart_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsInChartParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetDescendantsByPositionId(Position_AllLowerByPositionId_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsByPositionIdParams]", model);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> GetDescendantsByPositionIds(Position_InChart_Input_Model model, Position_InChartIds_Input_Model idsModel)
        {
            var table = new DataTable();
            table.Columns.Add("Id", typeof(long));
            foreach (var item in idsModel.positionIds)
            {
                table.Rows.Add(item);
            }

            var param = new DynamicParameters();
            param.Add("@positionIds", table.AsTableValuedParameter("dbo.Ids_ListType"));

            DynamicParameters lastParam = DynamicParameterManager.Create(model);
            lastParam.AddDynamicParams(param);


            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsInChartByPositionIdsParams]", lastParam);
            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Position_List_Model>> SearchPositionsParentsUtil(Position_Search_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Position_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_SearchPositionsParentsUtil]", model);

            return new SPResult<Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Position_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<long> PositioPeronnelCount(long Type, CancellationToken cancellationToken)
        {
            return await Table.Where(w => !w.IsDelete && w.Type == Type).CountAsync(cancellationToken);
        }
        public async Task<Position> GetFirstNodeByOrgId(int OrgId, CancellationToken cancellationToken, bool IsDeleted = false)
        {
            var data = await Table.Where(x => x.ParentId == 0 && x.OrganizationId == OrgId &&
            x.IsDelete == IsDeleted).FirstOrDefaultAsync(cancellationToken);
            if (data != null)
                return data;
            else
                return null;
        }

        public async Task<List<Position>> GetByIds(List<int> ids, CancellationToken cancellationToken)
        {
            return await Table.Where(w => ids.Contains(w.Id) && w.OrganizationId != null && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

        public async Task<List<Position>> GetByOrganizationId(int organizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.OrganizationId == organizationId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }


        public async Task<List<Position>> GetPositionsByOrganizationAndType(int organizationId, PersonnelBySectionSplitor type, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.OrganizationId == organizationId && w.Type == (int)type && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

    }
}

