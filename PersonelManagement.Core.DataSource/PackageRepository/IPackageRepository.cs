using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IPackageRepository : IRepository<Package>
	{
		Task<PagedResult<Package>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<Package>> ListByIds(List<long> ids, CancellationToken cancellationToken);
	}
}

