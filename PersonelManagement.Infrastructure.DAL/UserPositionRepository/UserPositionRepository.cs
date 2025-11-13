using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.CommonModels;
using Service.Infrastructure.DAL.Repositories;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects.DataClasses;
using System.Drawing.Printing;
using System.Linq.Expressions;
using System.Threading;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;
namespace PersonelManagement.Infrastructure.DAL
{

    public class UserPositionRepository : Repository<UserPosition>, IUserPositionRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserPositionRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SPResult<Subsidy_UserPosition_List_Model>> GetByParam(Subsidy_UserPosition_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserPositionByParams]", model);
            return new SPResult<Subsidy_UserPosition_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserPosition_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<Subsidy_UserPosition_List_Model>> GetUpperUserIdsInChart(Subsidy_UserPosition_InChart model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUpperUserIdsInChart]", model);
            return new SPResult<Subsidy_UserPosition_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserPosition_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }


        public async Task<SPResult<Subsidy_UserPosition_Id_Model>> GetUpperUserIdsInChart(Subsidy_UserPosition_Id_InChart model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUpperUserIdsInChart]", model);
            return new SPResult<Subsidy_UserPosition_Id_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserPosition_Id_Model()
                {
                    result = result.dataT.Select(x => x.UserId).ToList(),
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<Subsidy_UserPosition_List_Model>> SearchAllLowerUserPositions(Subsidy_UserPosition_Id_InChart model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_SearchAllLowerUserPositions]", model);
            return new SPResult<Subsidy_UserPosition_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserPosition_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<Subsidy_Position_Get_FirstBoss_Model>> GetFirstBossinChart(Subsidy_Position_FirstBoss_Input_Model model)
        {
            var result = await QueryHelper.GetQueryFirstOrDefaultAsync<Subsidy_Position_Get_FirstBoss_Model>(_unitOfWork, "[dbo].[usp_GetFirstBossinChart]", model);

            return new SPResult<Subsidy_Position_Get_FirstBoss_Model>
            {
                data = new Subsidy_Position_Get_FirstBoss_Model
                {
                    UserId = result.data != null ? result.data.UserId : -1,
                },
                isSuccessful = result.isSuccessful
            };
        }
        public async Task<List<UserPosition>> GetByUserIdAndOrganizationIdAsync(long UserId, int organizationId, CancellationToken cancellationToken, params Expression<Func<UserPosition, object>>[] includes)
        {
            Subsidy_UserPosition_List_Input_Model model = new Subsidy_UserPosition_List_Input_Model()
            {
                userId = UserId,
                orgId = organizationId,
                pageSize = int.MaxValue,
            };
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserPositionByParams]", model);

            var data = result.dataT
                .Select(x=> new UserPosition()
                {
                    UserId = x.UserId,
                    CreatedByUserId = x.CreatedByUserId,
                    CreatedOnDate = x.CreatedOnDate,
                    DeletedByUserId = x.DeletedByUserId,
                    DeletedOnDate = x.DeletedOnDate,
                    Id = x.Id,
                    IsDelete = x.IsDelete,
                    LastModifiedByUserId = x.LastModifiedByUserId,
                    LastModifiedOnDate = x.LastModifiedOnDate,
                }).ToList();
            return data;
        }
    }
}

