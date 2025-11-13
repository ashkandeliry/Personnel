using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserJobRepository : IRepository<UserJob>
	{
		Task<PagedResult<UserJob>> ListAsync(int PageIndex, int Pagesize, long UserId ,CancellationToken cancellationToken);
	}
}

