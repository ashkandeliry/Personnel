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

    public class UserPositionRepository : Repository<UserPosition>, IUserPositionRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserPositionRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SPResult<UserPosition_List_Model>> GetByParam(UserPosition_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserPositionByParams]", model);
            return new SPResult<UserPosition_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserPosition_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<UserPosition_List_Model>> GetUpperUserIdsInChart(UserPosition_InChart model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUpperUserIdsInChart]", model);
            return new SPResult<UserPosition_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserPosition_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<List<UserPosition>> GetByUserIdAsync(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

        public async Task<SPResult<UserPosition_Id_Model>> GetUpperUserIdsInChart(UserPosition_Id_InChart model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUpperUserIdsInChart]", model);
            return new SPResult<UserPosition_Id_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserPosition_Id_Model()
                {
                    result = result.dataT.Select(x => x.UserId).ToList(),
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<SPResult<UserPosition_List_Model>> SearchAllLowerUserPositions(UserPosition_Id_InChart model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_SearchAllLowerUserPositions]", model);
            return new SPResult<UserPosition_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserPosition_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<Position_Get_FirstBoss_Model>> GetFirstBossinChart(Position_FirstBoss_Input_Model model)
        {
            var result = await QueryHelper.GetQueryFirstOrDefaultAsync<Position_Get_FirstBoss_Model>(_unitOfWork, "[dbo].[usp_GetFirstBossinChart]", model);

            return new SPResult<Position_Get_FirstBoss_Model>
            {
                data = new Position_Get_FirstBoss_Model
                {
                    UserId = result.data != null ? result.data.UserId : -1,
                },
                isSuccessful = result.isSuccessful
            };
        }
        public async Task<List<UserPosition>> GetByUserIdAndOrganizationIdAsync(long UserId, int organizationId, CancellationToken cancellationToken)
        {
            UserPosition_List_Input_Model model = new UserPosition_List_Input_Model()
            {
                userId = UserId,
                orgId = organizationId,
                pageSize = int.MaxValue,
            };
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserPosition_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserPositionByParams]", model);

            var data = result.dataT
                .Select(x => new UserPosition()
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
                    PositionId = x.PositionId,
                    Position = new Position { Name = x.Name }
                }).ToList();
            return data;
        }

        public async Task<List<UserPosition>> GetByPositionIdAsync(int positionId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.PositionId == positionId).ToListAsync(cancellationToken);
        }

        public async Task<List<UserPosition>> GetByPositionIdAsync(int positionId, bool isDeleted, CancellationToken cancellationToken)
        {
            if (!isDeleted)
                return await Table.Where(w => w.PositionId == positionId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
            else
                return await Table.Where(w => w.PositionId == positionId && w.DeletedOnDate != null).ToListAsync(cancellationToken);

        }

        public async Task<List<UserPosition>> GetByPositionIds(List<int> positionIds, CancellationToken cancellationToken)
        {
            return await Table.Where(w => positionIds.Contains(w.PositionId) && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

        public async Task<List<UserPosition>> GetAllForElasticsAsync(CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }
}

