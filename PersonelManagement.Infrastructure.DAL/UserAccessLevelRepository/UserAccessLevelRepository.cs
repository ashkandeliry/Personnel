using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
	public class UserAccessLevelRepository : Repository<UserAccessLevel>, IUserAccessLevelRepository
	{
		public UserAccessLevelRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}

        public async Task<PagedResult<UserAccessLevel>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).Include(i => i.UserOrganization).ThenInclude(i => i.User).Include(i => i.UserOrganization).ThenInclude(i => i.Organization).Where(w=>w.DeletedByUserId == null).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).Include(i => i.UserOrganization).ThenInclude(i => i.User).Include(i => i.UserOrganization).ThenInclude(i => i.Organization).Where(w => w.DeletedByUserId == null).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<List<UserAccessLevel>> GetByUserOrganization(long userorganizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserOrganizationId == userorganizationId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }
}

