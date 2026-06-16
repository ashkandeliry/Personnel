using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class UsersSatisfactionRepository : Repository<UsersSatisfaction>, IUsersSatisfactionRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public UsersSatisfactionRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;

        }
        public async Task<PagedResult<UsersSatisfaction>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<List<UsersSatisfaction>> ListByYear_Month_UserId(int year, int month, long? userId, CancellationToken cancellationToken)
        {
            if (userId == null)
                return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month).ToListAsync(cancellationToken);
            else
                return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.UserId == userId).ToListAsync(cancellationToken);
        }

        public async Task<List<UsersSatisfaction>> ListByYear_Month_Day(int year, int month, int day, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.CreatedOnDate.Day == day).Include(i => i.User).ToListAsync(cancellationToken);
        }
        public async Task<List<UsersSatisfaction>> ListByYear_Month_OranId(int year, int month, int orgId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.OrganizationId == orgId).ToListAsync(cancellationToken);
        }
        public async Task<List<UsersSatisfaction>> ListByYaer_Month_PositionId_OranId(int year, int month, int positionid, int orgnizationId, CancellationToken cancellationToken)
        {
            return await Table.Include(u => u.User).ThenInclude(p => p.UserPositions).
                Where(w => w.CreatedOnDate.Year == year &&
                w.CreatedOnDate.Month == month &&
                w.OrganizationId == orgnizationId &&
                w.User.UserPositions.Any(p => p.PositionId == positionid))
                .ToListAsync(cancellationToken);
        }
        public async Task<List<UsersSatisfaction>> ListByYaer_Month_OrganId_UserId(int year, int month, int orgId, long? userId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.OrganizationId == orgId && w.UserId == userId).ToListAsync(cancellationToken);
        }
        public async Task<SPResult<GetSatisfactionsByUserDTOList>> GetByParam(GetSatisfactionsVM model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<GetSatisfactionsByUserDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserSatisfactionByParams]", model);
            return new SPResult<GetSatisfactionsByUserDTOList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new GetSatisfactionsByUserDTOList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
    }
}

