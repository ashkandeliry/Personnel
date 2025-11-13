using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IPackageRoleLogRepository : IRepository<PackageRoleLog>
	{
		Task<PagedResult<PackageRoleLog>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
	}
}

