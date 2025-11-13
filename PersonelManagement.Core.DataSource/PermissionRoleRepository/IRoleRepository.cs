using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IRoleRepository : IRepository<Role>
	{
		Task<PagedResult<Role>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<Role>> GetRoutList(CancellationToken cancellationToken);
		Task<bool> HasChild(long RoleId, CancellationToken cancellationToken);
		Task<int> ChildCount(long RoleId, CancellationToken cancellationToken);
	}
}

