using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserAccessLevelRepository : IRepository<UserAccessLevel>
	{
		Task<PagedResult<UserAccessLevel>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<UserAccessLevel>> GetByUserOrganization (long organizationId, CancellationToken cancellationToken);
	}
}

