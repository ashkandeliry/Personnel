using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
	public class UserAccessLevelRepository : Repository<UserAccessLevel>, IUserAccessLevelRepository
	{
		public UserAccessLevelRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}

        public Task<PagedResult<UserAccessLevel>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //TODO move to sp - dont use include
        //public async Task<PagedResult<UserAccessLevel>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        //{
        //	int TotalCount = 0;
        //	TotalCount = await Table.Where(w=>!w.IsDelete).Include(i=>i.UserOrganization).ThenInclude(i=>i.User).Include(i => i.UserOrganization).ThenInclude(i => i.Organization).CountAsync(cancellationToken);
        //	return await Table.Where(w => !w.IsDelete).Include(i => i.UserOrganization).ThenInclude(i => i.User).Include(i => i.UserOrganization).ThenInclude(i => i.Organization).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        //}
    }
}

