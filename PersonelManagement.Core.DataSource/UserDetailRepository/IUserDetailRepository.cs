using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserDetailRepository : IRepository<UserDetail>
	{
		Task<PagedResult<UserDetail>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<UserDetail> GetByUserId(long UserId, CancellationToken cancellationToken);
        
    }
}

