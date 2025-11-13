using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserContractRepository : IRepository<UserContract>
	{
        Task<PagedResult<UserContract>> List(int PageIndex, int Pagesize, long UserId, CancellationToken cancellationToken);

    }
}

