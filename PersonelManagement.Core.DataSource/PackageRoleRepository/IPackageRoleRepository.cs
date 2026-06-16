using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IPackageRoleRepository : IRepository<PackageRole>
	{
		Task<PagedResult<PackageRole>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<PackageRole>> GetByPackageId (long packageId,CancellationToken cancellationToken);
	}
}

