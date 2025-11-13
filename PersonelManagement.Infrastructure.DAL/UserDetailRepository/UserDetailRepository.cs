using GetWay.Share.Model.Personel.Core.Model.PersonnelV2._0.UserDetail;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using System.Linq.Dynamic.Core;


namespace PersonelManagement.Infrastructure.DAL
{
    public class UserDetailRepository : Repository<UserDetail>, IUserDetailRepository
    {
        public UserDetailRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }

        public async Task<UserDetail> GetByUserId(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<HRBoxLibrary.Helper.Utilities.PagedResult<UserDetail>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
    }
}

