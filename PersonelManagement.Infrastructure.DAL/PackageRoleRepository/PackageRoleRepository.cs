using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
//using System.Linq.Dynamic.Core;
namespace PersonelManagement.Infrastructure.DAL
{
	public class PackageRoleRepository : Repository<PackageRole>, IPackageRoleRepository
	{
		public PackageRoleRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}
		public async Task<PagedResult<PackageRole>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
		{
			int TotalCount = 0;
			TotalCount = await Table.Where(w => !w.IsDelete).Include(i=>i.Package).CountAsync(cancellationToken);
			return await Table.Where(w => !w.IsDelete).Include(i => i.Package).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
		}
		public async Task<List<PackageRole>> GetByPackageId(long packageId, CancellationToken cancellationToken)
		{
			return await Table.Where(w => w.PackageId == packageId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }
}

