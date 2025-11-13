using Dapper;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Test;
using Service.Infrastructure.DAL.Repositories;
using System.Data;
using System.Linq.Expressions;
using static PersonelManagement.Core.Model.Position.PositionDapper;

namespace PersonelManagement.Infrastructure.DAL
{
    public class PositionRepository : Repository<Position>, IPositionRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestInfo _requestInfo;

        public PositionRepository(PersonnelDbv20Context dbContext, IUnitOfWork unitOfWork, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
            _requestInfo = requestInfo;
        }

        public async Task<SPResult<Subsidy_Position_List_Model>> GetByParam(Subsidy_Position_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetPositionByParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetParentUtilByParam(Subsidy_Position_ParentUtil_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetParentsUtilByParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetByWithoutParentParams(Subsidy_Position_WithoutParent_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetPositionsByWithoutParentParams]", model).ConfigureAwait(false);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetOrganizationDepartmentByParams(Subsidy_Organization_Department_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetOrganizationDepartmentByParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetAllUperByPositionIdParams(Subsidy_Position_AllUper_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetAllUperPositionByPositionIdParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsParams(Subsidy_Position_AllLower_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsInChartParams(Subsidy_Position_AllLowerInChart_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsInChartParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsByPositionIdParams(Subsidy_Position_AllLowerByPositionId_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsByPositionIdParams]", model);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsInChartByPositionIdsParams(Subsidy_Position_InChart_Input_Model model, Subsidy_Position_InChartIds_Input_Model idsModel)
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


            var result = await QueryHelper.GetQueryMultipleParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetAllLowerPositionsInChartByPositionIdsParams]", lastParam);
            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_Position_List_Model>> SearchPositionsParentsUtil(Subsidy_Position_Search_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_Position_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_SearchPositionsParentsUtil]", model);

            return new SPResult<Subsidy_Position_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new Subsidy_Position_List_Model()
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
        public async Task<Position> GetFirstNodeByOrgId(long OrgId, CancellationToken cancellationToken, bool IsDeleted = false)
        {
            var data = await Table.Where(x => x.ParentId == 0 && x.OrganizationId == OrgId &&
            x.IsDelete == IsDeleted).FirstOrDefaultAsync(cancellationToken);
            if (data != null)
                return data;
            else
                return null;
        }
    }
}

