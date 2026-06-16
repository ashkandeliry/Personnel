using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
	public class UsersLocationRepository : Repository<UsersLocation>, IUsersLocationRepository
	{
		public UsersLocationRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}
		public async Task<PagedResult<UsersLocation>> ListAsync(int PageIndex, int Pagesize, CancellationToken cancellationToken)
		{
			int TotalCount = 0;
			TotalCount = await Table.CountAsync(cancellationToken);
			return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
		}
        public async Task<List<UsersLocation>> GetUsersByLocationTypeIdAsync(long locationTypeId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.LocationTypeId == locationTypeId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

        public async Task<List<UsersLocation>> GetByUserIdAsync(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }  
}

 