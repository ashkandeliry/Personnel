using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUsersLocationRepository : IRepository<UsersLocation>
	{
		Task<PagedResult<UsersLocation>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
	}
}

