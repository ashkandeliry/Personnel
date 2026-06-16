using GetWay.Share.Model.Personel.Core.Model.PersonnelFinal;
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
    public class UserDetailRepository : Repository<UserDetail>, IUserDetailRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserDetailRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDetail> GetByUserIdAsync(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<UserDetail>> GetAllForElasticsAsync(CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task<PagedResult<UserDetail>> ListAsync(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<SPResult<List<UserDetailOuputDTO>>> GetByParamsAsync(UserDetail_GetByParam_Filter_Model model)
        {
            return await QueryHelper.GetJsonResultAsync<List<UserDetailOuputDTO>>(_unitOfWork, "[dbo].[usp_GetUserDetailByParams]", model);
        }


        public async Task<SPResult<List<UserDetailOuputDTO>>> GetUserDetailBossesInChartAsync(UserDetail_BossesInChart_Filter_Model model)
        {
            return await QueryHelper.GetJsonResultAsync<List<UserDetailOuputDTO>>(_unitOfWork, "[dbo].[usp_GetUserDetailBossesInChart]", model);
        }


        public async Task<SPResult<List<UserDetailOuputDTO>>> GetAllLowerUserPositionsAsync(UserDetail_AllLowerUserPositions_Filter_Model model)
        {
            return await QueryHelper.GetJsonResultAsync<List<UserDetailOuputDTO>>(_unitOfWork, "[dbo].[usp_GetAllLowerUserPositions]", model);
        }

    }
}

