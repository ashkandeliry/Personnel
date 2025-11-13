using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using System.Threading;

namespace PersonelManagement.Infrastructure.DAL
{
	public class RoleRepository : Repository<Role>, IRoleRepository
	{
		public RoleRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}

        //TODO set to Private - remove from interface
        public async Task<int> ChildCount(long RoleId, CancellationToken cancellationToken)
        {
            return await Table.Where(x => x.ParentId == RoleId && x.IsDelete == false).CountAsync(cancellationToken);
        }

        public async Task<List<Role>> GetRoutList(CancellationToken cancellationToken)
        {
			return await Table.Where(x=>x.ParentId == null && x.IsDelete == false).ToListAsync(cancellationToken);
        }

        public async Task<bool> HasChild(long RoleId , CancellationToken cancellationToken)
        {
            return await ChildCount(RoleId,cancellationToken) > 0 ? true : false;
        }

        public async Task<PagedResult<Role>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
		{
			int TotalCount = 0;
			TotalCount = await Table.Where(w=>!w.IsDelete).CountAsync(cancellationToken);
			return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
		}
	}
}

