using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserAccessLevelsLogRepository : IRepository<UserAccessLevelsLog>
	{
		Task<PagedResult<UserAccessLevelsLog>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
	}
}

